const button = document.querySelector("#check-script");
const status = document.querySelector("#script-status");

button.addEventListener("click", () => {
    status.textContent = "JavaScript работает.";
});
