// "save page as -> complete" in chrome/firefox stores the files above next to the page, but keeps integrity and
// crossorigin. a page opened via file:// cannot make cors requests, so both attributes block these local copies
// and the map breaks. load them again without the two attributes. the cdn urls of the generated page never start
// with file: and stay protected by their hash.
document.querySelectorAll('link[integrity], script[integrity]').forEach(function(blocked)
{
    const url = blocked.href || blocked.src;
    if (!url.startsWith('file:'))
        return;

    // document.write keeps the order, so both scripts have run before the map script.
    document.write(blocked.tagName === 'LINK'
        ? '<link rel="stylesheet" href=' + JSON.stringify(url) + '>'
        : '<script src=' + JSON.stringify(url) + '><\/script>');

    // otherwise a copy saved again would keep the blocked tag as well.
    blocked.remove();
});
