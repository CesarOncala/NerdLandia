// // // Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// // // for details on configuring this project to bundle and minify static web assets.

// // // Write your JavaScript code.
// // document.
// // querySelector('nav.main-header').
// // addEventListener('click',()=>{

// //     if(document.querySelector(".navbar-search-block[display:none]").length>0){
// //         document.querySelector("a[data-widget='navbar-search']").click()

// //     }

// // })

// $(function(){


//     debugger;
//     var url = window.location.pathname, 
//         urlRegExp = new RegExp(url.replace(/\/$/,'') + "$"); // create regexp to match current url pathname and remove trailing slash if present as it could collide with the link in navigation in case trailing slash wasn't present there
//         // now grab every link from the navigation
//         $('.menu a').each(function(){
//             // and test its normalized href against the url pathname regexp
//             if(urlRegExp.test(this.href.replace(/\/$/,''))){
//                 $(this).addClass('active');
//             }
//         });


// });


// Imagens externas (TMDb, IGDB, GIFs de terceiros) podem sair do ar com o tempo.
// Quando uma imagem falha, troca por uma imagem local de acordo com o contexto.
function aplicarImagemPadrao(img) {
    if (!(img instanceof HTMLImageElement) || img.dataset.fallbackApplied) return;
    img.dataset.fallbackApplied = 'true';

    if (img.classList.contains('img-circle')) {
        img.src = '/adminlte3/dist/img/avatar.png';
    } else if (img.closest('.carousel-item') || img.closest('.thumbnail')) {
        img.src = '/img/banner-padrao.svg';
    } else {
        img.src = '/img/sem-capa.svg';
    }
}

window.addEventListener('error', function (event) { aplicarImagemPadrao(event.target); }, true);

// Imagens que falharam antes deste script carregar
document.querySelectorAll('img').forEach(function (img) {
    if (img.complete && img.naturalWidth === 0) aplicarImagemPadrao(img);
});
