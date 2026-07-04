document.addEventListener("submit", function (e) {
    if (e.target.id === "contactForm") {
        e.preventDefault();
        let form = new FormData(e.target);

        fetch("/Home/SendContact", {
            method: "POST",
            body: form
        })
            .then(async response => {
                if (!response.ok) {
                    alert(await response.text());
                    return;
                }
                alert("Заявка отправлена!");
                e.target.reset();
            });
    }
});

document.getElementById("resumeFile").onchange = function () {
    let data = new FormData();
    data.append("file", this.files[0]);

    fetch("/Home/UploadResume", {
        method: "POST",
        body: data
    })
        .then(response => response.text())
        .then(path => {
            document.getElementById("ResumeUrl").value = path;
        });
}
