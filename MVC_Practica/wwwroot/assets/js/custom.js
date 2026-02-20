
let elems = document.querySelectorAll(".add-to-basket");

elems.forEach(elem => {
    elem.addEventListener("click", function () {

        let WorkId = parseInt(this.getAttribute("data-id"));

        fetch(`home/AddWorkToBasket?id=${WorkId}`, {
            method: 'POST',
            headers: {
                'Accept': 'application/json, text/plain, */*',
                'Content-Type': 'application/json'
            },
        }).then(res => res.json())
            .then(res => {
                document.querySelector(".cart-count").innerText = res;
                Swal.fire({
                    position: "top-end",
                    icon: "success",
                    title: "Your work has been Success",
                    showConfirmButton: false,
                    timer: 1500
                });
            });
    })
});


const registerPaswwordIcons = document.querySelectorAll(".register-password-eye");

registerPaswwordIcons.forEach(icon => {
    icon.addEventListener("click", function () {
        if (this.previousElementSibling.getAttribute("type") == "password") {
            this.previousElementSibling.setAttribute("type", "text")
            this.classList.remove("fa-eye");
            this.classList.add("fa-eye-slash");
        } else {
            this.previousElementSibling.setAttribute("type", "password")
            this.classList.add("fa-eye");
            this.classList.remove("fa-eye-slash")
        }      
    })
})




