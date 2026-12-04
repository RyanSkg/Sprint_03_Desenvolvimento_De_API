// Manda para o login se não estiver logado.
exigirLogin();

// Monta a barra de navegação marcando "Produtos".
montarNavbar('produtos');

// Guarda os modais do Bootstrap.
const modalProduto = new bootstrap.Modal(document.getElementById('modal-produto'));
const modalExcluir = new bootstrap.Modal(document.getElementById('modal-excluir'));

// Pega o formulário do produto.
const formProduto = document.getElementById('form-produto');

// Guarda a lista de produtos carregada (usada para preencher o formulário de edição).
let produtos = [];

// Guarda o Id do produto que vai ser excluído.
let idParaExcluir = null;

// Guarda o temporizador da busca, para não chamar a API a cada letra digitada.
let temporizadorBusca = null;

// Só o administrador vê o botão "Novo produto" e a coluna de ações.
if (ehAdministrador()) {
    document.getElementById('botao-novo').classList.remove('d-none');
    document.querySelectorAll('.acoes-admin').forEach(elemento => elemento.classList.remove('d-none'));
}

// Carrega as categorias nos dois selects (filtro e formulário) usando GET /api/categorias.
async function carregarCategorias() {
    try {
        // Busca as categorias.
        const resposta = await api.get('/categorias');

        // Monta as opções.
        const opcoes = resposta.dados.map(c => `<option value="${c.id}">${escaparHtml(c.nome)}</option>`).join('');

        // Preenche o select do filtro.
        document.getElementById('filtro-categoria').innerHTML = '<option value="">Todas as categorias</option>' + opcoes;

        // Preenche o select do formulário.
        document.getElementById('produto-categoria').innerHTML = '<option value="">Selecione...</option>' + opcoes;
    } catch (erro) {
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    }
}

// Carrega os produtos na tabela usando GET /api/produtos (com os filtros na URL).
async function carregarProdutos() {
    // Monta os filtros da URL.
    const parametros = new URLSearchParams();
    const busca = document.getElementById('filtro-busca').value.trim();
    const categoriaId = document.getElementById('filtro-categoria').value;
    if (busca) parametros.append('busca', busca);
    if (categoriaId) parametros.append('categoriaId', categoriaId);

    try {
        // Busca os produtos.
        const resposta = await api.get('/produtos?' + parametros.toString());

        // Guarda a lista.
        produtos = resposta.dados;

        // Mostra a quantidade encontrada.
        document.getElementById('contador').textContent = resposta.mensagem;

        // Desenha a tabela.
        desenharTabela();
    } catch (erro) {
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    }
}

// Desenha as linhas da tabela com a lista de produtos.
function desenharTabela() {
    // Pega o corpo da tabela.
    const tabela = document.getElementById('tabela-produtos');

    // Se não houver produtos, mostra uma linha avisando.
    if (produtos.length === 0) {
        tabela.innerHTML = '<tr><td colspan="6" class="text-center text-muted py-4">Nenhum produto encontrado.</td></tr>';
        return;
    }

    // Monta uma linha para cada produto.
    tabela.innerHTML = produtos.map(p => `
        <tr>
            <td>
                <div class="fw-semibold">${escaparHtml(p.nome)}</div>
                <div class="small text-muted">${escaparHtml(p.descricao || '')}</div>
                <div class="small text-muted d-md-none">${escaparHtml(p.categoriaNome)}</div>
            </td>
            <td class="d-none d-md-table-cell"><span class="badge text-bg-light border">${escaparHtml(p.categoriaNome)}</span></td>
            <td class="text-end">${formatarMoeda(p.preco)}</td>
            <td class="text-end d-none d-sm-table-cell">
                <span class="${p.quantidadeEmEstoque <= 5 ? 'text-danger fw-semibold' : ''}">${p.quantidadeEmEstoque}</span>
            </td>
            <td class="d-none d-lg-table-cell">
                ${p.ativo ? '<span class="badge text-bg-success">Ativo</span>' : '<span class="badge text-bg-secondary">Inativo</span>'}
            </td>
            <td class="coluna-acoes text-end ${ehAdministrador() ? '' : 'd-none'}">
                <button class="btn btn-sm btn-outline-primary" onclick="abrirEdicao(${p.id})" title="Editar"><i class="bi bi-pencil"></i></button>
                <button class="btn btn-sm btn-outline-danger" onclick="abrirExclusao(${p.id})" title="Excluir"><i class="bi bi-trash"></i></button>
            </td>
        </tr>`).join('');
}

// Abre o formulário vazio para cadastrar um produto novo.
function abrirCadastro() {
    // Limpa o formulário.
    formProduto.reset();
    formProduto.classList.remove('was-validated');
    document.getElementById('alerta-modal').innerHTML = '';

    // Sem Id = cadastro novo.
    document.getElementById('produto-id').value = '';
    document.getElementById('produto-ativo').checked = true;

    // Troca o título.
    document.getElementById('titulo-modal').textContent = 'Novo produto';

    // Abre o modal.
    modalProduto.show();
}

// Abre o formulário preenchido para editar um produto.
function abrirEdicao(id) {
    // Procura o produto na lista carregada.
    const produto = produtos.find(p => p.id === id);

    // Limpa a validação anterior.
    formProduto.classList.remove('was-validated');
    document.getElementById('alerta-modal').innerHTML = '';

    // Preenche os campos.
    document.getElementById('produto-id').value = produto.id;
    document.getElementById('produto-nome').value = produto.nome;
    document.getElementById('produto-descricao').value = produto.descricao || '';
    document.getElementById('produto-preco').value = produto.preco;
    document.getElementById('produto-estoque').value = produto.quantidadeEmEstoque;
    document.getElementById('produto-categoria').value = produto.categoriaId;
    document.getElementById('produto-ativo').checked = produto.ativo;

    // Troca o título.
    document.getElementById('titulo-modal').textContent = 'Editar produto';

    // Abre o modal.
    modalProduto.show();
}

// Salva o formulário: POST quando é novo e PUT quando é edição.
formProduto.addEventListener('submit', async (evento) => {
    // Impede o navegador de recarregar a página.
    evento.preventDefault();

    // Mostra os erros de validação do Bootstrap e para se o formulário estiver inválido.
    formProduto.classList.add('was-validated');
    if (!formProduto.checkValidity()) {
        return;
    }

    // Monta o objeto no formato do ProdutoRequestDto.
    const dados = {
        nome: document.getElementById('produto-nome').value,
        descricao: document.getElementById('produto-descricao').value,
        preco: Number(document.getElementById('produto-preco').value),
        quantidadeEmEstoque: Number(document.getElementById('produto-estoque').value),
        categoriaId: Number(document.getElementById('produto-categoria').value),
        ativo: document.getElementById('produto-ativo').checked
    };

    // Pega o Id (vazio = cadastro novo).
    const id = document.getElementById('produto-id').value;

    // Bloqueia o botão enquanto salva.
    const botao = document.getElementById('botao-salvar');
    botao.disabled = true;

    try {
        // Escolhe entre POST (novo) e PUT (edição).
        const resposta = id ? await api.put('/produtos/' + id, dados) : await api.post('/produtos', dados);

        // Fecha o modal.
        modalProduto.hide();

        // Mostra a mensagem de sucesso.
        mostrarAlerta('alerta', 'success', resposta.mensagem);

        // Atualiza a tabela.
        await carregarProdutos();
    } catch (erro) {
        // Mostra os erros da API dentro do modal (nome repetido, preço inválido...).
        mostrarAlerta('alerta-modal', 'danger', erro.message, erro.erros);
    } finally {
        botao.disabled = false;
    }
});

// Abre a confirmação de exclusão.
function abrirExclusao(id) {
    // Procura o produto na lista.
    const produto = produtos.find(p => p.id === id);

    // Guarda o Id.
    idParaExcluir = id;

    // Mostra o nome no modal.
    document.getElementById('nome-excluir').textContent = produto.nome;

    // Abre o modal.
    modalExcluir.show();
}

// Confirma a exclusão usando DELETE /api/produtos/{id}.
document.getElementById('botao-confirmar-exclusao').addEventListener('click', async () => {
    try {
        // Exclui o produto.
        await api.delete('/produtos/' + idParaExcluir);

        // Fecha o modal.
        modalExcluir.hide();

        // Mostra a mensagem de sucesso.
        mostrarAlerta('alerta', 'success', 'Produto excluído com sucesso.');

        // Atualiza a tabela.
        await carregarProdutos();
    } catch (erro) {
        modalExcluir.hide();
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    }
});

// Botão "Novo produto".
document.getElementById('botao-novo').addEventListener('click', abrirCadastro);

// Busca enquanto digita, esperando 400 ms depois da última tecla.
document.getElementById('filtro-busca').addEventListener('input', () => {
    clearTimeout(temporizadorBusca);
    temporizadorBusca = setTimeout(carregarProdutos, 400);
});

// Filtra ao trocar a categoria.
document.getElementById('filtro-categoria').addEventListener('change', carregarProdutos);

// Carrega as categorias e depois os produtos quando a página abre.
carregarCategorias().then(carregarProdutos);
