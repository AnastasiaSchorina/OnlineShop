
$(window).scroll(function () {
    if ($(window).scrollTop() > 300)
    {       
        $('#top').fadeIn();
    }
    else {     
        $('#top').fadeOut();
    }
       
    });

$('#top').click(function () {
    $('html, body').animate({ scrollTop: 0 }, 0);  
    return false;
});

$(document).ready(function () {
    const shouldOpen = sessionStorage.getItem('offcanvasCart'); 
  
    if (shouldOpen === 'true') {
        sessionStorage.removeItem('offcanvasCart');
        const offcanvasEl = document.getElementById('offcanvasCart');
        
        if (offcanvasEl) {
            const offcanvas = new bootstrap.Offcanvas(offcanvasEl);
            offcanvas.show();
        }
    }
});

//$('.offCanvas-delete-Product').click(function () {
    
//    sessionStorage.setItem('offcanvasCart', 'true');  
//});

