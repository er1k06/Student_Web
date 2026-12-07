document.addEventListener("DOMContentLoaded", function () {

    const statusSelect = document.getElementById("taskStatus");
    const isDoneInput = document.getElementById("isDone");
    const inProgressInput = document.getElementById("inProgress");

    if (!statusSelect || !isDoneInput || !inProgressInput) {
        return;
    }

    // Set initial status
    if (isDoneInput.value === "True") {
        statusSelect.value = "Completed";
    }
    else if (inProgressInput.value === "True") {
        statusSelect.value = "InProgress";
    }
    else {
        statusSelect.value = "Pending";
    }

    statusSelect.addEventListener("change", function () {

        isDoneInput.value = statusSelect.value === "Completed";
        inProgressInput.value = statusSelect.value === "InProgress";

    });
});