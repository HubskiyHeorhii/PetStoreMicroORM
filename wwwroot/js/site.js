document.addEventListener("DOMContentLoaded", function () {
    const deleteForms = document.querySelectorAll(".delete-confirm");

    deleteForms.forEach(function (form) {
        form.addEventListener("submit", function (event) {
            const confirmed = confirm(
                "Ви впевнені, що хочете видалити цей запис?"
            );

            if (!confirmed) {
                event.preventDefault();
            }
        });
    });
});
