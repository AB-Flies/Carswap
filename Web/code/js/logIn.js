let logInExtra = 0;
let registerExtra = 0;
let recoverExtra = 0;

window.onload = function () {
    let button = document.getElementById('GoToRegister')
    button.addEventListener('click', function (event) {
        event.preventDefault();
        ShowRegister();
    });
    let buttons = document.getElementsByClassName('hide-log-in');
    for (button of buttons) {
        button.addEventListener('click', function (event) {
            event.preventDefault();
            HideLogInMenu();
        })
    }
    button = document.getElementById('ShowLogIn')
    button.addEventListener('click', function (event) {
        event.preventDefault();
        ShowLogInMenu();
    })
    button = document.getElementById('GoToLogIn')
    button.addEventListener('click', function (event) {
        event.preventDefault();
        ShowLogIn();
    })

};

function ShowLogInMenu() {
    unMarkAll();
    let login = document.getElementById('modalSignin')
    login.style.pointerEvents = "auto";
    login.style.opacity = "1";
    login.style.zIndex = "1";
    ShowLogIn();

    let loginForms = document.getElementsByClassName('log-in-form')
    for (let form of loginForms) {
        form.value = '';
    }
}

function HideLogInMenu() {
    let login = document.getElementById('modalSignin')
    login.style.pointerEvents = "none";
    login.style.zIndex = "-1";
    login.style.opacity = "0";
    HideRecover();
}

function ShowRegister() {
    HideRecover();
    let iniciarSesion = document.getElementsByClassName('iniciar-sesion');
    for (let element of iniciarSesion) {
        element.style.transform = 'translateX(-100%)';
    }
    iniciarSesion = document.getElementsByClassName('registrarse');
    for (let element of iniciarSesion) {
        element.style.transform = 'translateX(-100%)';
    }
    let menu = document.getElementById('LogInMenu');
    menu.style.height = (500 + registerExtra) + 'px';
}

function ShowLogIn() {
    let iniciarSesion = document.getElementsByClassName('iniciar-sesion');
    for (let element of iniciarSesion) {
        element.style.transform = 'translateX(0)';
    }
    iniciarSesion = document.getElementsByClassName('registrarse');
    for (let element of iniciarSesion) {
        element.style.transform = 'translateX(0)';
    }
    let menu = document.getElementById('LogInMenu');
    menu.style.height = (450 + logInExtra) + 'px'
}

let RecoverShown = false;
function ToggleRecover() {
    if (RecoverShown)
        HideRecover();
    else
        ShowRecover();
}

function ShowRecover() {
    let MoveDowns = document.getElementsByClassName('move-down')
    for (let element of MoveDowns) {
        element.style.top = '0px'
    }
    let menu = document.getElementById('LogInMenu');
    menu.style.height = (590 + logInExtra + recoverExtra) + 'px'
    let RecoverForm = document.getElementsByClassName('recover-form')
    for (let element of RecoverForm) {
        element.classList.add('down')
    }
    RecoverShown = true;
}

function HideRecover() {
    unMark('recover_email')
    let MoveDowns = document.getElementsByClassName('move-down')
    for (let element of MoveDowns) {
        element.style.top = '-140px'
    }
    let menu = document.getElementById('LogInMenu');
    menu.style.height = (450 + logInExtra) + 'px'
    let RecoverForm = document.getElementsByClassName('recover-form')
    for (let element of RecoverForm) {
        element.classList.remove('down')
    }
    RecoverShown = false;
}

function unMarkAll() {
    let ids = [
        'log_in_email',
        'log_in_password',
        'recover_email',
        'register_email',
        'register_password',
        'register_repeat'
    ]

    for (let id of ids) {
        unMark(id);
    }

    logInExtra = 0
    recoverExtra = 0
    registerExtra = 0
}

function unMark(id, foo = '') {
    let element = document.getElementById(id)
    if (!element.classList.contains('is-invalid') && !element.classList.contains('is-valid'))
        return;

    let validFeedback = [
        "recover_email",
        "register_repeat"
    ]
    
    console.log(id, element.classList, validFeedback.find(e => e == element.id) != undefined)
    if (element.classList.contains('is-invalid') ||
        (validFeedback.find(e => e == id) != undefined && element.classList.contains('is-valid'))) {
        console.log(true)
        refreshSize(id, -1)
    }
    element.classList.remove('is-invalid')
    element.classList.remove('is-valid')
}

function invalid(id, text) {
    unMark(id);
    let element = document.getElementById(id)
    element.classList.add('is-invalid')
    refreshSize(id);

    if (text != "") {
        let feedback = document.getElementById(id + '_invalid_feedback')
        if (feedback != null) {
            feedback.innerText = text
        }
    }
}

function valid(id, text) {
    unMark(id);
    let element = document.getElementById(id)
    element.classList.add('is-valid')

    if (text != "") {

        let feedback = document.getElementById(id + '_valid_feedback')
        if (feedback != null) {
            feedback.innerText = text
            refreshSize(id)
        } 
    }
}

function refreshSize(id, factor = 1) {
    let change = 0
    if (id.startsWith('log_in')) {
        change -= logInExtra
        logInExtra += 21 * factor
        logInExtra = Math.max(logInExtra, 0)
        change += logInExtra
    }
    else if (id.startsWith('recover')) {
        change -= recoverExtra
        recoverExtra += 21 * factor
        recoverExtra = Math.max(recoverExtra, 0)
        change += recoverExtra
        let recoverMenu = document.getElementById('recover_div');
        recoverMenu.style.height = (parseInt(recoverMenu.style.height.substring(0, 3)) + change) + 'px'
    }
    else {
        change -= registerExtra
        registerExtra += 21 * factor
        registerExtra = Math.max(registerExtra, 0)
        change += registerExtra
    }
        console.log(id, change)

    let menu = document.getElementById('LogInMenu');
    menu.style.height = (parseInt(menu.style.height.substring(0, 3)) + change) + 'px'
}
