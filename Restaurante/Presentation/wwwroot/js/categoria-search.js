$("#busca").keyup(function() {
    $.get("/Categoria/Search", { termo: $(this).val() }, function(html) {
        $("#listaCategorias").html(html);
    });
});
