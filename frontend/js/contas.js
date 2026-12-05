// Manda para o login se não estiver logado.
exigirLogin();

// Monta a barra de navegação marcando "Contas".
montarNavbar('contas');

// Guarda os modais do Bootstrap.
const modalConta = new bootstrap.Modal(document.getElementById('modal-conta'));
const modalExcluir = new bootstrap.Modal(document.getElementById('modal-excluir'));

// Pega o formulário da conta.
const formConta = document.getElementById('form-conta');

// Guarda a lista de contas carregada (usada para preencher o formulário de edição).
let contas = [];

// Guarda o Id da conta que vai ser encerrada.
let idParaExcluir = null;

// Guarda o temporizador da busca, para não chamar a API a cada letra digitada.
let temporizadorBusca = null;

// Escolhe a cor do selo de cada tipo de conta.
const coresDosTipos = { 'Corrente': 'text-bg-primary', 'Poupança': 'text-bg-success', 'Empresarial': 'text-bg-warning' };

// Só o administrador vê o botão "Abrir conta" e a coluna de ações.
if (ehAdministrador()) {
    document.getElementById('botao-novo').classList.remove('d-none');
    document.querySelectorAll('.acoes-admin').forEach(elemento => elemento.classList.remove('d-none'));
}

// Carrega as contas na tabela usando GET /api/contas (com os filtros na URL).
async function carregarContas() {
    // Monta os filtros da URL.
    const parametros = new URLSearchParams();
    const busca = document.getElementById('filtro-busca').value.trim();
    const tipo = document.getElementById('filtro-tipo').value;
    if (busca) parametros.append('busca', busca);
    if (tipo) parametros.append('tipo', tipo);

    try {
        // Busca as contas.
        const resposta = await api.get('/contas?' + parametros.toString());

        // Guarda a lista.
        contas = resposta.dados;

        // Mostra a quantidade encontrada.
        document.getElementById('contador').textContent = resposta.mensagem;

        // Atualiza o resumo e a tabela.
        atualizarResumo();
        desenharTabela();
    } catch (erro) {
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    }
}

// Atualiza os cartões de resumo (quantidade e saldo total).
function atualizarResumo() {
    // Soma o saldo de todas as contas da lista.
    let total = 0;
    for (const conta of contas) {
        total += conta.saldo;
    }

    // Mostra os valores.
    document.getElementById('resumo-quantidade').textContent = contas.length;
    document.getElementById('resumo-saldo').textContent = formatarMoeda(total);
}

// Desenha as linhas da tabela com a lista de contas.
function desenharTabela() {
    // Pega o corpo da tabela.
    const tabela = document.getElementById('tabela-contas');

    // Se não houver contas, mostra uma linha avisando.
    if (contas.length === 0) {
        tabela.innerHTML = '<tr><td colspan="8" class="text-center text-muted py-4">Nenhuma conta encontrada.</td></tr>';
        return;
    }

    // Monta uma linha para cada conta.
    tabela.innerHTML = contas.map(c => `
        <tr>
            <td class="fw-semibold">${c.numeroConta}</td>
            <td>
                <div>${escaparHtml(c.titular)}</div>
                <span class="badge ${coresDosTipos[c.tipo] || 'text-bg-secondary'} d-md-none">${escaparHtml(c.tipo)}</span>
            </td>
            <td class="d-none d-md-table-cell"><span class="badge ${coresDosTipos[c.tipo] || 'text-bg-secondary'}">${escaparHtml(c.tipo)}</span></td>
            <td class="text-end fw-semibold">${formatarMoeda(c.saldo)}</td>
            <td class="text-end d-none d-lg-table-cell">${c.tipo === 'Empresarial' ? formatarMoeda(c.limiteDeEmprestimo) : '<span class="text-muted">-</span>'}</td>
            <td class="d-none d-lg-table-cell">${escaparHtml(c.gerenteNome)}</td>
            <td class="d-none d-lg-table-cell">${new Date(c.dataDeAbertura).toLocaleDateString('pt-BR')}</td>
            <td class="coluna-acoes text-end ${ehAdministrador() ? '' : 'd-none'}">
                <button class="btn btn-sm btn-outline-primary" onclick="abrirEdicao(${c.id})" title="Editar"><i class="bi bi-pencil"></i></button>
                <button class="btn btn-sm btn-outline-danger" onclick="abrirExclusao(${c.id})" title="Encerrar"><i class="bi bi-trash"></i></button>
            </td>
        </tr>`).join('');
}

// Mostra o campo de limite só quando o tipo é Empresarial.
function atualizarCampoLimite() {
    // Verifica o tipo escolhido.
    const ehEmpresarial = document.getElementById('conta-tipo').value === 'Empresarial';

    // Mostra ou esconde o campo.
    document.getElementById('grupo-limite').classList.toggle('d-none', !ehEmpresarial);

    // O limite só é obrigatório para conta empresarial.
    document.getElementById('conta-limite').required = ehEmpresarial;
}

// Abre o formulário vazio para abrir uma conta nova.
function abrirCadastro() {
    // Limpa o formulário.
    formConta.reset();
    formConta.classList.remove('was-validated');
    document.getElementById('alerta-modal').innerHTML = '';

    // Sem Id = conta nova.
    document.getElementById('conta-id').value = '';

    // Troca o título e ajusta o campo de limite.
    document.getElementById('titulo-modal').textContent = 'Abrir conta';
    atualizarCampoLimite();

    // Abre o modal.
    modalConta.show();
}

// Abre o formulário preenchido para editar uma conta.
function abrirEdicao(id) {
    // Procura a conta na lista carregada.
    const conta = contas.find(c => c.id === id);

    // Limpa a validação anterior.
    formConta.classList.remove('was-validated');
    document.getElementById('alerta-modal').innerHTML = '';

    // Preenche os campos.
    document.getElementById('conta-id').value = conta.id;
    document.getElementById('conta-titular').value = conta.titular;
    document.getElementById('conta-tipo').value = conta.tipo;
    document.getElementById('conta-saldo').value = conta.saldo;
    document.getElementById('conta-limite').value = conta.limiteDeEmprestimo > 0 ? conta.limiteDeEmprestimo : '';

    // Troca o título e ajusta o campo de limite.
    document.getElementById('titulo-modal').textContent = 'Editar conta ' + conta.numeroConta;
    atualizarCampoLimite();

    // Abre o modal.
    modalConta.show();
}

// Salva o formulário: POST quando é conta nova e PUT quando é edição.
formConta.addEventListener('submit', async (evento) => {
    // Impede o navegador de recarregar a página.
    evento.preventDefault();

    // Mostra os erros de validação do Bootstrap e para se o formulário estiver inválido.
    formConta.classList.add('was-validated');
    if (!formConta.checkValidity()) {
        return;
    }

    // Pega o tipo escolhido.
    const tipo = document.getElementById('conta-tipo').value;

    // Monta o objeto no formato do ContaRequestDto (limite zero quando não é empresarial).
    const dados = {
        titular: document.getElementById('conta-titular').value,
        tipo: tipo,
        saldo: Number(document.getElementById('conta-saldo').value),
        limiteDeEmprestimo: tipo === 'Empresarial' ? Number(document.getElementById('conta-limite').value) : 0
    };

    // Pega o Id (vazio = conta nova).
    const id = document.getElementById('conta-id').value;

    // Bloqueia o botão enquanto salva.
    const botao = document.getElementById('botao-salvar');
    botao.disabled = true;

    try {
        // Escolhe entre POST (nova) e PUT (edição).
        const resposta = id ? await api.put('/contas/' + id, dados) : await api.post('/contas', dados);

        // Fecha o modal.
        modalConta.hide();

        // Mostra a mensagem de sucesso.
        mostrarAlerta('alerta', 'success', resposta.mensagem);

        // Atualiza a tabela.
        await carregarContas();
    } catch (erro) {
        // Mostra os erros da API dentro do modal.
        mostrarAlerta('alerta-modal', 'danger', erro.message, erro.erros);
    } finally {
        botao.disabled = false;
    }
});

// Abre a confirmação de encerramento.
function abrirExclusao(id) {
    // Procura a conta na lista.
    const conta = contas.find(c => c.id === id);

    // Guarda o Id.
    idParaExcluir = id;

    // Mostra o número e o titular no modal.
    document.getElementById('nome-excluir').textContent = conta.numeroConta + ' (' + conta.titular + ')';

    // Abre o modal.
    modalExcluir.show();
}

// Confirma o encerramento usando DELETE /api/contas/{id}.
document.getElementById('botao-confirmar-exclusao').addEventListener('click', async () => {
    try {
        // Encerra a conta.
        await api.delete('/contas/' + idParaExcluir);

        // Fecha o modal, avisa e atualiza a tabela.
        modalExcluir.hide();
        mostrarAlerta('alerta', 'success', 'Conta encerrada com sucesso.');
        await carregarContas();
    } catch (erro) {
        // Ex.: 409 "Não é possível encerrar a conta ...: ela ainda tem saldo".
        modalExcluir.hide();
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    }
});

// Botão "Abrir conta".
document.getElementById('botao-novo').addEventListener('click', abrirCadastro);

// Mostra ou esconde o limite ao trocar o tipo.
document.getElementById('conta-tipo').addEventListener('change', atualizarCampoLimite);

// Busca enquanto digita, esperando 400 ms depois da última tecla.
document.getElementById('filtro-busca').addEventListener('input', () => {
    clearTimeout(temporizadorBusca);
    temporizadorBusca = setTimeout(carregarContas, 400);
});

// Filtra ao trocar o tipo.
document.getElementById('filtro-tipo').addEventListener('change', carregarContas);

// Carrega a tabela quando a página abre.
carregarContas();
