document.addEventListener("DOMContentLoaded", function () {
    const container = document.getElementById("articlesContainer");
    const addBtn = document.getElementById("addArticleBtn");

    function createArticleRow(index) {
        const div = document.createElement("div");
        div.className = "row article-row";

        div.innerHTML = `
            <div class="col-md-3">
                <input name="articles[${index}].Reference" placeholder="Référence" class="form-control" />
            </div>
            <div class="col-md-4">
                <input name="articles[${index}].Designation" placeholder="Désignation" class="form-control" />
            </div>
            <div class="col-md-2">
                <input type="number" name="articles[${index}].Quantite" placeholder="Qté" class="form-control" value="1" min="1" />
            </div>
            <div class="col-md-2">
                <input type="number" step="0.01" name="articles[${index}].Prix" placeholder="Prix" class="form-control" value="0.00" />
            </div>
            <div class="col-md-1">
                <button type="button" class="btn btn-outline-danger remove-article">x</button>
            </div>
        `;
        return div;
    }

    let idx = 0;

    addBtn?.addEventListener("click", function () {
        container.appendChild(createArticleRow(idx++));
    });

    container?.addEventListener("click", function (e) {
        if (e.target && e.target.classList.contains("remove-article")) {
            e.target.closest(".article-row").remove();
        }
    });

    // add one initial row
    if (container && container.children.length === 0) {
        container.appendChild(createArticleRow(idx++));
    }
});
