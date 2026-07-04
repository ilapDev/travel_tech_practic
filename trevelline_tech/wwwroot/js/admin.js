const menu = document.querySelectorAll(".menu-item");
const overlay = document.querySelector(".modal-overlay");
const body = document.getElementById("modalBody");
const title = document.getElementById("modalTitle");

menu.forEach(item => {
    item.addEventListener("click", function (e) {
        e.preventDefault();
        menu.forEach( x => x.classList.remove("active"));
        this.classList.add("active");
        loadSection(this.dataset.section);
    });
});

function loadSection(section) {
    fetch("/Admin/" + section)
        .then(response => response.text())
        .then(html => {
            document.getElementById("adminContent").innerHTML = html;
        });
}

function openCreateTeam() {
    fetch("/Admin/CreateTeam")
        .then(response => response.text())
        .then(html => {
            openModal("Новый сотрудник", html);
        });
}

document.addEventListener("submit", function (e) {
    if (e.target.id !== "teamForm") return;
    e.preventDefault();
    const form = new FormData(e.target);
    fetch("/Admin/SaveTeam", {
        method: "POST",
        body: form
    })
    .then(response => {
        if(response.ok) {
            overlay.classList.remove("active");
            loadSection("Team");
        }
    });
}); 

function editTeam(id) {
    fetch("/Admin/EditTeam?id=" + id)
        .then(response => response.text())
        .then(html => {
            openModal("Редактирование сотрудника", html)
        });
}
function deleteTeam (id) {
    const requestHtml = 

        `
            <div class="delete-modal">
                <p>
                    Вы действительно хотите удалить сотрудника?
                </p>
                <div class="delete-buttons">
                    <button class="btn-cancel">
                        Отмена
                    </button>
                    <button class="btn-delete-confirm">
                        Удалить
                    </button>
                </div>
            </div>
        `
    openModal("Удаление", requestHtml);
    document.querySelector(".btn-cancel").onclick =  function() {
        overlay.classList.remove("active");
    };

    document.querySelector(".btn-delete-confirm").onclick =  function() {
        fetch("/Admin/DeleteTeam", {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded"
            },
            body: "id=" + id
        })

        .then(response => {
            if (response.ok) {
                overlay.classList.remove("active");
                loadSection("Team");
            }
        });
    };
}

function editHero() {
    fetch("/Admin/EditHero")
        .then(response => response.text())
        .then(html => {
            openModal("Редактирование Hero", html);
        });

}

document.getElementById("closeModal").onclick = () => {
    overlay.classList.remove("active");
};

function createHeroSubtitle() {
    fetch("/Admin/CreateHeroSubtitle")
        .then(r => r.text())
        .then(html => {
            openModal("Добавление подзаголовка", html);
        });
}

function editHeroSubtitle(id) {
    fetch("/Admin/EditHeroSubtitle?id=" + id)
        .then(response => response.text())
        .then(html => {
            openModal("Редактирование", html);
        });
}

function deleteHeroSubtitle(id) {
    if (!confirm("Удалить?"))
        return;

    fetch("/Admin/DeleteHeroSubtitle?id=" + id)
        .then(() => {
            loadSection("Hero");
        });
}
function createHeroStat(){
    fetch("/Admin/CreateHeroStat")
        .then(response => response.text())
        .then(html => openModal("Статистика",html));
}

function editHeroStat(id){
    fetch("/Admin/EditHeroStat?id="+id)
        .then(response => response.text())
        .then(html => openModal("Статистика",html));
}

function deleteHeroStat(id){
    if(!confirm("Удалить?"))
        return;
    fetch("/Admin/DeleteHeroStat?id="+id)
        .then(() => loadSection("Hero"));
}

function createVacancy(){
    fetch("/Admin/CreateVacancy")
        .then(response => response.text())
        .then(html => {
            openModal("Новая вакансия",html);
        });
}

function editVacancy(id){
    fetch("/Admin/EditVacancy?id="+id)
        .then(response => response.text())
        .then(html => {
            openModal("Редактирование вакансии",html);
        });
}

function deleteVacancy(id){
    if(!confirm("Удалить вакансию?"))
        return;

    fetch("/Admin/DeleteVacancy?id="+id)
        .then(() => {
            loadSection("Vacancies");
        });
}

function createClient(){
    fetch("/Admin/CreateClient")
        .then(response => response.text())
        .then(html => {
            openModal("Новый клиент",html);
        });
}
function editClient(id){
    fetch("/Admin/EditClient?id="+id)
        .then(response => response.text())
        .then(html => {
            openModal("Редактирование клиента",html);
        });
}

function deleteClient(id){
    if(!confirm("Удалить клиента?"))
        return;

    fetch("/Admin/DeleteClient?id="+id)
        .then(()=>{
            loadSection("Clients");
        });
}

function createGallery(){
    fetch("/Admin/CreateGallery")
        .then(response => response.text())
        .then(html => {
            openModal("Новое фото",html);
        });
}

function editGallery(id){
    fetch("/Admin/EditGallery?id="+id)
        .then(response => response.text())
        .then(html => {
            openModal("Редактирование",html);
        });
}

function deleteGallery(id){
    if(!confirm("Удалить изображение?"))
        return;
    fetch("/Admin/DeleteGallery?id="+id)
        .then(() => { 
            loadSection("Gallery");
        });
}
function openModal(header, html) {
    title.innerText = header;
    body.innerHTML = html;
    overlay.classList.add("active");
}

document.addEventListener("submit", function(e){
    if(e.target.id === "clientForm"){
        e.preventDefault();
        let form = new FormData(e.target);

        fetch("/Admin/SaveClient",{
            method:"POST",
            body:form
        }).then(() => {
            overlay.classList.remove("active");
            loadSection("Clients");
        });
    }
});

document.addEventListener("submit", function (e) {
    if (e.target.id !== "heroForm") return;
    e.preventDefault();

    const form = new FormData(e.target);
    fetch("/Admin/SaveHero", {
        method: "POST",
        body: form
    })
        .then(() => {
            overlay.classList.remove("active");
            loadSection("Hero");
        });
});

document.addEventListener("submit", function(e){
    if(e.target.id === "heroSubtitleForm"){
        e.preventDefault();
        let form = new FormData(e.target);

        fetch("/Admin/SaveHeroSubtitle",{
            method: "POST",
            body: form
        }).then(() => {
            overlay.classList.remove("active");
            loadSection("Hero");
        });
    }
});

document.addEventListener("submit", function(e){
    if(e.target.id === "heroStatForm"){
        e.preventDefault();
        let form = new FormData(e.target);

        fetch("/Admin/SaveHeroStat",{
            method: "POST",
            body: form
        }).then(() => {
            overlay.classList.remove("active");
            loadSection("Hero");
        });
    }
});

document.addEventListener("submit", function(e){
    if(e.target.id === "vacancyForm"){
        e.preventDefault();
        let form = new FormData(e.target);

        fetch("/Admin/SaveVacancy",{
            method:"POST",
            body:form
        }).then(() => {
            overlay.classList.remove("active");
            loadSection("Vacancies");
        });
    }
});

document.addEventListener("submit", function(e){
    if(e.target.id === "galleryForm"){
        e.preventDefault();
        let form = new FormData(e.target);

        fetch("/Admin/SaveGallery", {
            method: "POST",
            body: form
        })
            .then(async response => {
                const text = await response.text();

                if (!response.ok) {
                    console.error(text);
                    alert(text);
                    return;
                }
                overlay.classList.remove("active");
                loadSection("Gallery");
            })
        .catch(console.error);
    }
});

document.addEventListener("submit", function(e){

    if(e.target.id === "directionForm"){
        e.preventDefault();
        let form = new FormData(e.target);

        fetch("/Admin/SaveDirection",{
            method: "POST",
            body: form
        }).then(() => {
            overlay.classList.remove("active");
            loadSection("Directions");
        });
    }
});
function createDirection(){
    fetch("/Admin/CreateDirection")
        .then(response => response.text())
        .then(html=>{
            openModal("Новое направление",html);
        });
}

function editDirection(id){
    fetch("/Admin/EditDirection?id="+id)
        .then(response => response.text())
        .then(html=>{
            openModal("Редактирование",html);
        });
}

function deleteDirection(id){
    if(!confirm("Удалить направление?"))
        return;

    fetch("/Admin/DeleteDirection?id="+id)
        .then(() => {
            loadSection("Directions");
        });
}

function createTimeline() {
    fetch("/Admin/EditTimeline")
        .then(response => response.text())
        .then(html => {
            openModal("Новая запись", html);
        });
}

function editTimeline(id) {
    fetch("/Admin/EditTimeline?id=" + id)
        .then(response => response.text())
        .then(html => {
            openModal("Редактирование записи", html);
        });
}

function viewApplication(id) {
    fetch("/Admin/ApplicationDetails?id=" + id)
        .then(response => response.text())
        .then(html => {
            openModal("Заявка", html);
        });
}

async function postForm(url, form) {
    const response = await fetch(url, {
        method: "POST",
        body: form
    });

    const text = await response.text();
    if (!response.ok) {
        console.error(text);
        alert(text);
        return false;
    }
    return true;
}
function deleteTimeline(id) {
    if (!confirm("Удалить запись?"))
        return;
    fetch("/Admin/DeleteTimeline?id=" + id, {
        method: "POST"
    })
        .then(() => loadSection("Timeline"));
}

function createOffice() {
    fetch("/Admin/EditOffice")
        .then(response => response.text())
        .then(html => openModal("Добавить офис", html));
}

function editOffice(id) {
    fetch("/Admin/EditOffice?id=" + id)
        .then(response => response.text())
        .then(html => openModal("Редактирование офиса", html));
}

function deleteOffice(id) {
    if (!confirm("Удалить офис?"))
        return;

    fetch("/Admin/DeleteOffice?id=" + id, {
        method: "POST"
    }).then(() => loadSection("Offices"));
}

document.addEventListener("submit", async (e) => {
    if (e.target.id === "officeForm") {
        e.preventDefault();

        const form = new FormData(e.target);
        const ok = await postForm("/Admin/SaveOffice", form);

        if (ok) {
            overlay.classList.remove("active");
            loadSection("Offices");
        }
    }
});

function createBenefit() {
    fetch("/Admin/EditBenefit")
        .then(response => response.text())
        .then(html => openModal("Добавить плюшку", html));
}

function editBenefit(id) {
    fetch("/Admin/EditBenefit?id=" + id)
        .then(response => response.text())
        .then(html => openModal("Редактирование плюшки", html));
}
function deleteBenefit(id) {
    if (!confirm("Удалить?"))
        return;

    fetch("/Admin/DeleteBenefit?id=" + id, {
        method: "POST"
    }).then(() => loadSection("Benefits"));
}

document.addEventListener("submit", async (e) => {
    if (e.target.id === "benefitForm") {
        e.preventDefault();

        const form = new FormData(e.target);
        const ok = await postForm("/Admin/SaveBenefit", form);

        if (ok) {
            overlay.classList.remove("active");
            loadSection("Benefits");
        }
    }
});

document.addEventListener("submit", async (e) => {
    if (e.target.id === "timelineForm") {
        e.preventDefault();

        const form = new FormData(e.target);
        const ok = await postForm("/Admin/SaveTimeline", form);

        if (ok) {
            overlay.classList.remove("active");
            loadSection("Timeline");
        }
    }
});

document.addEventListener("change", async (e) => {
    if (e.target.id === "officeImage") {
        const file = e.target.files[0];
        if (!file) return;

        const formData = new FormData();
        formData.append("image", file);
        formData.append("folder", "offices");

        const response = await fetch("/Admin/UploadImage", {
            method: "POST",
            body: formData
        });

        if (!response.ok) {
            alert("Ошибка загрузки фото");
            return;
        }

        const url = await response.text();

        document.getElementById("OfficePhoto").value = url;
        document.getElementById("officePreview").src = url;
    }
});

function deleteApplication(id) {
    fetch("/Admin/DeleteApplication?id=" + id, {
        method: "POST"
    }).then(() => loadSection("Applications"));
}

document.addEventListener("change", function (e) {
    let data = new FormData();
    data.append("image", e.target.files[0]);
    data.append("folder", "gallery");

    fetch("/Admin/UploadImage", {
        method: "POST",
        body: data
    })
        .then(response => response.text())
        .then(path => {
            document.getElementById("MediaPath").value = path;
            document.getElementById("galleryPreview").src = path;
        });
});


document.addEventListener("change", function (e) {
    if (e.target.id === "teamImage") {
        let data = new FormData();
        data.append("image", e.target.files[0]);
        data.append("folder", "team");

        fetch("/Admin/UploadImage", {
            method: "POST",
            body: data
        })
            .then(response => response.text())
            .then(path => {
                document.getElementById("TeamPhoto").value = path;
                document.getElementById("teamPreview").src = path;
            });
    }
});

document.addEventListener("change", function (e) {
    if (e.target.id === "clientImage") {
        let data = new FormData();
        data.append("image", e.target.files[0]);
        data.append("folder", "clients");

        fetch("/Admin/UploadImage", {
            method: "POST",
            body: data
        })
            .then(response => response.text())
            .then(path => {
                document.getElementById("ClientLogo").value = path;
                document.getElementById("clientPreview").src = path;
            });
    }
});

window.onclick = function (e) {
    if (e.target === overlay)
        overlay.classList.remove("active");
}

document.addEventListener("DOMContentLoaded", () => {
    loadSection("Dashboard");
});