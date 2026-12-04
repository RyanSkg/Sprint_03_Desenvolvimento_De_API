// Manda para o login se não estiver logado.
exigirLogin();

// Monta a barra de navegação marcando "Categorias".
montarNavbar('categorias');

// Guarda os modais do Bootstrap.
const modalCategoria = new bootstrap.Modal(document.getElementById('modal-categoria'));
const modalExcluir = new bootstrap.Modal(document.getElementById('modal-excluir'));

// Pega o formulário da categoria.
const formCategoria = document.getElementById('form-categoria');

// Guarda a lista de categorias carregada.
let categorias = [];

// Guarda o Id da categoria que vai ser excluída.
let idParaExcluir = null;

// Só o administrador vê o botão "Nova categoria" e a coluna de ações.
if (ehAdministrador()) {
    document.getElementById('botao-novo').classList.remove('d-none');
    document.querySelectorAll('.acoes-admin').forEach(elemento => elemento.classList.remove('d-none'));
}

// Carrega as categorias na tabela usando GET /api/categorias.
async function carregarCategorias() {
    try {
        // Busca as categorias.
        const resposta = await api.get('/categorias');

        // Guarda a lista.
        categorias = resposta.dados;

        // Mostra a quantidade encontrada.
        document.getElementById('contador').textContent = resposta.mensagem;

        // Desenha a tabela.
        desenharTabela();
    } catch (erro) {
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    }
}

// Desenha as linhas da tabela.
function desenharTabela() {
    // Pega o corpo da tabela.
    const tabela = document.getElementById('tabela-categorias');

    // Se não houver categorias, mostra uma linha avisando.
    if (categorias.length === 0) {
        tabela.innerHTML = '<tr><td colspan="4" class="text-center text-muted py-4">Nenhuma categoria cadastrada.</td></tr>';
        return;
    }

    // Monta uma linha para cada categoria.
    tabela.innerHTML = categorias.map(c => `
        <tr>
            <td class="fw-semibold">${escaparHtml(c.nome)}</td>
            <td class="d-none d-md-table-cell text-muted">${escaparHtml(c.descricao || '')}</td>
            <td class="text-end"><span class="badge text-bg-primary">${c.quantidadeDeProdutos}</span></td>
            <td class="coluna-acoes text-end ${ehAdministrador() ? '' : 'd-none'}">
                <button class="btn btn-sm btn-outline-primary" onclick="abrirEdicao(${c.id})" title="Editar"><i class="bi bi-pencil"></i></button>
                <button class="btn btn-sm btn-outline-danger" onclick="abrirExclusao(${c.id})" title="Excluir"><i class="bi bi-trash"></i></button>
            </td>
        </tr>`).join('');
}

// Abre o formulário vazio para cadastrar uma categoria nova.
function abrirCadastro() {
    formCategoria.reset();
    formCategoria.classList.remove('was-validated');
    document.getElementById('alerta-modal').innerHTML = '';
    document.getElementById('categoria-id').value = '';
    document.getElementById('titulo-modal').textContent = 'Nova categoria';
    modalCategoria.show();
}

// Abre o formulário preenchido para editar uma categoria.
function abrirEdicao(id) {
    // Procura a categoria na lista carregada.
    const categoria = categorias.find(c => c.id === id);

    // Limpa a validação anterior e preenche os campos.
    formCategoria.classList.remove('was-validated');
    document.getElementById('alerta-modal').innerHTML = '';
    document.getElementById('categoria-id').value = categoria.id;
    document.getElementById('categoria-nome').value = categoria.nome;
    document.getElementById('categoria-descricao').value = categoria.descricao || '';
    document.getElementById('titulo-modal').textContent = 'Editar categoria';
    modalCategoria.show();
}

// Salva o formulário: POST quando é nova e PUT quando é edição.
formCategoria.addEventListener('submit', async (evento) => {
    // Impede o navegador de recarregar a página.
    evento.preventDefault();

    // Mostra os erros de validação do Bootstrap e para se o formulário estiver inválido.
    formCategoria.classList.add('was-validated');
    if (!formCategoria.checkValidity()) {
        return;
    }

    // Monta o objeto no formato do CategoriaRequestDto.
    const dados = {
        nome: document.getElementById('categoria-nome').value,
        descricao: document.getElementById('categoria-descricao').value
    };

    // Pega o Id (vazio = cadastro novo).
    const id = document.getElementById('categoria-id').value;

    // Bloqueia o botão enquanto salva.
    const botao = document.getElementById('botao-salvar');
    botao.disabled = true;

    try {
        // Escolhe entre POST (nova) e PUT (edição).
        const resposta = id ? await api.put('/categorias/' + id, dados) : await api.post('/categorias', dados);

        // Fecha o modal, avisa e atualiza a tabela.
        modalCategoria.hide();
        mostrarAlerta('alerta', 'success', resposta.mensagem);
        await carregarCategorias();
    } catch (erro) {
        // Mostra os erros da API dentro do modal.
        mostrarAlerta('alerta-modal', 'danger', erro.message, erro.erros);
    } finally {
        botao.disabled = false;
    }
});

// Abre a confirmação de exclusão.
function abrirExclusao(id) {
    const categoria = categorias.find(c => c.id === id);
    idParaExcluir = id;
    document.getElementById('nome-excluir').textContent = categoria.nome;
    modalExcluir.show();
}

// Confirma a exclusão usando DELETE /api/categorias/{id}.
document.getElementById('botao-confirmar-exclusao').addEventListener('click', async () => {
    try {
        // Exclui a categoria.
        await api.delete('/categorias/' + idParaExcluir);

        // Fecha o modal, avisa e atualiza a tabela.
        modalExcluir.hide();
        mostrarAlerta('alerta', 'success', 'Categoria excluída com sucesso.');
        await carregarCategorias();
    } catch (erro) {
        // Ex.: 409 "Não é possível excluir uma categoria que ainda possui produtos."
        modalExcluir.hide();
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    }
});

// Botão "Nova categoria".
document.getElementById('botao-novo').addEventListener('click', abrirCadastro);

// Carrega a tabela quando a página abre.
carregarCategorias();
