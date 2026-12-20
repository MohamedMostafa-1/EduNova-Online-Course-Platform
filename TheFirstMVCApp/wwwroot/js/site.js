const regForm = document.getElementById("regForm");

regForm.addEventListener("submit", (e) => {

    e.preventDefault();

    let frName = document.getElementById("frName").value.trim();
    let frEmail = document.getElementById("frEmail").value.trim();
    let frPassword = document.getElementById("frPassword").value;
    let frConfirmPassword = document.getElementById("frConfirmPassword").value;


    if (frName.length < 2) {
        alert("The Name is too short or empty *_*");
        return;
    }

    if (!frEmail.includes("@")) {
        alert("The Email hasn't @ *_*");
        return;
    }

    if (frPassword.length < 3) {
        alert("The Password is too short or empty *_*");
        return;
    }

    if (frConfirmPassword !== frPassword) {
        alert("The Password Don't Match");
        return;
    }

    alert("All Data Good");

    HTMLFormElement.prototype.submit.call(regForm);

});


const logForm = document.getElementById("LgForm");

logForm.addEventListener("submit", (e) => {

    e.preventDefault();

    let logEmail = document.getElementById("LgEmail").value.trim();
    let logPassword = document.getElementById("LgPassword").value;


    if (!logEmail.includes("@")) {
        alert("The Email hasn't @ *_*");
        return;
    }

    if (logPassword.length < 3) {
        alert("The Password is too short or empty *_*");
        return;
    }

    HTMLFormElement.prototype.submit.call(logForm);

});
