// Arquivo com as funções usadas por todas as páginas: chamadas à API, sessão do usuário e mensagens na tela.

// Endereço do back-end. O front-end roda separado (ex.: Live Server na porta 5500),
// então precisa do endereço completo da API. Troque aqui se a API rodar em outra porta.
const SERVIDOR_API = 'http://localhost:5080';

// Endereço base dos endpoints da API.
const API_URL = SERVIDOR_API + '/api';

// Pega o token JWT guardado no navegador.
function obterToken() {
    // Devolve o token ou null se o usuário não fez login.
    return localStorage.getItem('token');
}

// Pega os dados do usuário logado guardados no navegador.
function obterUsuario() {
    // Lê o texto salvo.
    const texto = localStorage.getItem('usuario');

    // Converte de volta para objeto (ou devolve null se não houver).
    return texto ? JSON.parse(texto) : null;
}

// Guarda o token e os dados do usuário depois do login.
function salvarSessao(dados) {
    // Guarda o token (o nome "access_token" segue o padrão OAuth2).
    localStorage.setItem('token', dados.access_token);

    // Guarda o usuário em texto JSON.
    localStorage.setItem('usuario', JSON.stringify(dados.usuario));
}

// Apaga a sessão e volta para a tela de login.
function sair() {
    // Apaga o token.
    localStorage.removeItem('token');

    // Apaga o usuário.
    localStorage.removeItem('usuario');

    // Volta para o login.
    window.location.href = 'index.html';
}

// Diz se o usuário logado é administrador.
function ehAdministrador() {
    // Pega o usuário logado.
    const usuario = obterUsuario();

    // Confere o perfil.
    return usuario !== null && usuario.perfil === 'Administrador';
}

// Manda para o login quem tentar abrir uma página protegida sem estar logado.
function exigirLogin() {
    // Verifica se não existe token.
    if (!obterToken()) {
        // Redireciona para o login.
        window.location.href = 'index.html';
    }
}

// Faz uma requisição para a API, já mandando o token e tratando os erros.
async function requisicao(metodo, caminho, corpo) {
    // Monta as opções da requisição.
    const opcoes = { method: metodo, headers: { 'Content-Type': 'application/json' } };

    // Pega o token.
    const token = obterToken();

    // Se existir token, manda no cabeçalho Authorization.
    if (token) {
        opcoes.headers['Authorization'] = 'Bearer ' + token;
    }

    // Se existir corpo (POST e PUT), transforma em JSON.
    if (corpo !== undefined) {
        opcoes.body = JSON.stringify(corpo);
    }

    // Envia a requisição e espera a resposta (se a API estiver desligada, o fetch lança erro).
    let resposta;
    try {
        resposta = await fetch(API_URL + caminho, opcoes);
    } catch {
        throw new Error('Não foi possível conectar à API em ' + SERVIDOR_API + '. Verifique se o back-end está rodando.');
    }

    // Se o token expirou durante o uso, encerra a sessão.
    if (resposta.status === 401 && token) {
        sair();
        return null;
    }

    // 204 No Content não tem corpo (é a resposta do DELETE).
    if (resposta.status === 204) {
        return null;
    }

    // Lê o corpo da resposta no formato padrão { sucesso, mensagem, dados, erros }.
    const json = await resposta.json();

    // Se o código HTTP for de erro (400, 403, 404, 409...), lança um erro com as mensagens da API.
    if (!resposta.ok) {
        const erro = new Error(json.mensagem || 'Erro ao comunicar com a API.');
        erro.erros = json.erros || [];
        erro.status = resposta.status;
        throw erro;
    }

    // Devolve a resposta.
    return json;
}

// Atalhos para cada verbo HTTP (Passo 15: GET, POST, PUT e DELETE).
const api = {
    get: (caminho) => requisicao('GET', caminho),
    post: (caminho, corpo) => requisicao('POST', caminho, corpo),
    put: (caminho, corpo) => requisicao('PUT', caminho, corpo),
    delete: (caminho) => requisicao('DELETE', caminho)
};

// Evita que textos digitados pelo usuário sejam interpretados como HTML.
function escaparHtml(texto) {
    // Cria um elemento vazio.
    const div = document.createElement('div');

    // Coloca o texto como texto puro.
    div.textContent = texto ?? '';

    // Devolve o HTML seguro.
    return div.innerHTML;
}

// Mostra um alerta do Bootstrap dentro do elemento informado.
function mostrarAlerta(idElemento, tipo, mensagem, erros) {
    // Monta a lista de erros (se houver mais de um, ou se forem diferentes da mensagem).
    let lista = '';
    if (erros && erros.length > 0 && !(erros.length === 1 && erros[0] === mensagem)) {
        lista = '<ul class="mb-0 mt-1">' + erros.map(e => `<li>${escaparHtml(e)}</li>`).join('') + '</ul>';
    }

    // Escreve o alerta na tela.
    document.getElementById(idElemento).innerHTML = `
        <div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
            ${escaparHtml(mensagem)}${lista}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Fechar"></button>
        </div>`;
}

// Faz o login enviando e-mail e senha como formulário (padrão OAuth2, o mesmo que o Swagger usa).
async function fazerLogin(email, senha) {
    // Monta o formulário com os nomes que o endpoint espera.
    const formulario = new URLSearchParams();
    formulario.append('grant_type', 'password');
    formulario.append('username', email);
    formulario.append('password', senha);

    // Envia para POST /api/auth/token (se a API estiver desligada, o fetch lança erro).
    let resposta;
    try {
        resposta = await fetch(API_URL + '/auth/token', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: formulario
        });
    } catch {
        throw new Error('Não foi possível conectar à API em ' + SERVIDOR_API + '. Verifique se o back-end está rodando.');
    }

    // Lê o corpo da resposta.
    const json = await resposta.json();

    // Se deu erro, lança com a mensagem da API.
    if (!resposta.ok) {
        const erro = new Error(json.mensagem || 'Não foi possível fazer login.');
        erro.erros = json.erros || [];
        throw erro;
    }

    // Devolve o token e os dados do usuário.
    return json;
}

// Formata um número como dinheiro em reais.
function formatarMoeda(valor) {
    return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}

// Monta a barra de navegação no topo das páginas protegidas.
function montarNavbar(paginaAtiva) {
    // Pega o usuário logado.
    const usuario = obterUsuario();

    // Escolhe a cor do selo do perfil.
    const corPerfil = ehAdministrador() ? 'bg-warning text-dark' : 'bg-secondary';

    // Escreve a navbar.
    document.getElementById('navbar').innerHTML = `
        <nav class="navbar navbar-expand-md navbar-dark bg-primary shadow-sm">
            <div class="container">
                <a class="navbar-brand fw-semibold" href="contas.html"><i class="bi bi-bank"></i> Sistema Bancário</a>
                <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#menu" aria-label="Abrir menu">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="menu">
                    <ul class="navbar-nav me-auto">
                        <li class="nav-item"><a class="nav-link ${paginaAtiva === 'contas' ? 'active' : ''}" href="contas.html">Contas</a></li>
                        <li class="nav-item"><a class="nav-link" href="${SERVIDOR_API}/swagger" target="_blank">Swagger</a></li>
                    </ul>
                    <div class="d-flex align-items-center gap-2 text-white">
                        <span class="small"><i class="bi bi-person-circle"></i> ${escaparHtml(usuario ? usuario.nome : '')}</span>
                        <span class="badge ${corPerfil}">${escaparHtml(usuario ? usuario.perfil : '')}</span>
                        <button class="btn btn-outline-light btn-sm" onclick="sair()"><i class="bi bi-box-arrow-right"></i> Sair</button>
                    </div>
                </div>
            </div>
        </nav>`;
}
