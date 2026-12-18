const roleSelect = document.GetElementById("roleSelect");
const doctorFields = document.GetElementById("doctorFields");

function toggleFields() {
    doctorFields.style.display = roleSelect.value === "Doctor" ? "block" : "none";
}
roleSelect.addEventListener("change", toggleFields);
toggleFields();