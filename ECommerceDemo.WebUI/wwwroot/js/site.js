// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Favori düğmesi sayfayı yenilemeden çalışır. Bir sorun olursa form normal şekilde gönderilir.
document.addEventListener('submit', async event => {
    const form = event.target;
    if (!form.matches('.favorite-form')) {
        return;
    }
    event.preventDefault();

    const button = form.querySelector('button');
    button.disabled = true;
    try {
        const response = await fetch(form.action, {
            method: 'POST',
            body: new FormData(form),
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        if (response.redirected) { // Oturum kapanmış, istek giriş sayfasına yönlendirilmiş
            location.href = '/Account/Login?returnUrl=' + encodeURIComponent(location.pathname + location.search);
            return;
        }
        if (!response.ok) {
            throw new Error(response.status);
        }

        // Aynı ürün sayfada birden çok yerde olabilir
        const isFavorite = form.elements.favorite.value === 'true';
        for (const other of document.querySelectorAll(`.favorite-form[data-product="${form.dataset.product}"]`)) {
            other.elements.favorite.value = !isFavorite;
            other.querySelector('button').setAttribute('aria-pressed', isFavorite);
            other.querySelector('i').className = isFavorite ? 'bi bi-heart-fill' : 'bi bi-heart';
        }
    } catch {
        form.submit();
    } finally {
        button.disabled = false;
    }
});
