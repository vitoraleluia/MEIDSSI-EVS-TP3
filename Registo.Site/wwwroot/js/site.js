const registration = document.querySelector("#registration");

registration?.addEventListener("submit", async (event) => {
    event.preventDefault();

    const form = event.currentTarget;
    const submitButton = form.querySelector('button[type="submit"]');
    const feedback = form.querySelector("[data-registration-feedback]");
    submitButton.disabled = true;
    feedback.replaceChildren();
    feedback.className = "";

    try {
        const response = await fetch(form.action, {
            method: "POST",
            body: new FormData(form)
        });

        if (response.ok || response.status === 422) {
            feedback.textContent = await response.text();
            feedback.className = response.ok ? "alert alert-success mt-3" : "alert alert-danger mt-3";
        } else {
            throw new Error(`Registration failed (${response.status})`);
        }
    } catch {
        feedback.textContent = "Não foi possível enviar o registo. Tente novamente.";
        feedback.className = "alert alert-danger mt-3";
    } finally {
        submitButton.disabled = false;
    }
});
