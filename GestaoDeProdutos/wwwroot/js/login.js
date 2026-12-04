// Se o usuário já estiver logado, vai direto para a lista de produtos.
if (obterToken()) {
    window.location.href = 'produtos.html';
}

// Pega o formulário de login.
const formLogin = document.getElementById('form-login');

// Trata o envio do formulário de login.
formLogin.addEventListener('submit', async (evento) => {
    // Impede o navegador de recarregar a página.
    evento.preventDefault();

    // Mostra os erros de validação do Bootstrap e para se o formulário estiver inválido.
    formLogin.classList.add('was-validated');
    if (!formLogin.checkValidity()) {
        return;
    }

    // Pega o botão para mostrar que está carregando.
    const botao = document.getElementById('botao-login');
    botao.disabled = true;

    // Tenta fazer o login na API.
    try {
        // POST /api/auth/login com e-mail e senha.
        const resposta = await api.post('/auth/login', {
            email: document.getElementById('login-email').value,
            senha: document.getElementById('login-senha').value
        });

        // Guarda o token e o usuário no navegador.
        salvarSessao(resposta.dados);

        // Vai para a lista de produtos.
        window.location.href = 'produtos.html';
    } catch (erro) {
        // Mostra a mensagem que veio da API (ex.: "E-mail ou senha inválidos.").
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    } finally {
        // Libera o botão de novo.
        botao.disabled = false;
    }
});

// Pega o formulário de cadastro.
const formRegistro = document.getElementById('form-registro');

// Trata o envio do formulário de cadastro.
formRegistro.addEventListener('submit', async (evento) => {
    // Impede o navegador de recarregar a página.
    evento.preventDefault();

    // Mostra os erros de validação do Bootstrap e para se o formulário estiver inválido.
    formRegistro.classList.add('was-validated');
    if (!formRegistro.checkValidity()) {
        return;
    }

    // Pega o botão para mostrar que está carregando.
    const botao = document.getElementById('botao-registro');
    botao.disabled = true;

    // Tenta criar a conta na API.
    try {
        // POST /api/auth/registrar com nome, e-mail e senha.
        const resposta = await api.post('/auth/registrar', {
            nome: document.getElementById('registro-nome').value,
            email: document.getElementById('registro-email').value,
            senha: document.getElementById('registro-senha').value
        });

        // Mostra a mensagem de sucesso.
        mostrarAlerta('alerta', 'success', resposta.mensagem + ' Agora é só entrar.');

        // Já preenche o e-mail no formulário de login.
        document.getElementById('login-email').value = resposta.dados.email;

        // Limpa o formulário de cadastro.
        formRegistro.reset();
        formRegistro.classList.remove('was-validated');

        // Volta para a aba "Entrar".
        bootstrap.Tab.getOrCreateInstance(document.querySelector('[data-bs-target="#aba-login"]')).show();
    } catch (erro) {
        // Mostra os erros que vieram da API (senha fraca, e-mail repetido...).
        mostrarAlerta('alerta', 'danger', erro.message, erro.erros);
    } finally {
        // Libera o botão de novo.
        botao.disabled = false;
    }
});
