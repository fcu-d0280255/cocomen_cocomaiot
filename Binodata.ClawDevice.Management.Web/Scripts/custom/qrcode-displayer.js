function QRImageDisplayer(selectorObj) {
    this.selectorItem = selectorObj;
}

QRImageDisplayer.prototype.Display = function (imag) {
    this.selectorItem.html(imag);
}

QRImageDisplayer.prototype.CreateQRImageHtml = function (base64Data) {
    var imag = "<img "+ "src='" + "data:image/jpg;base64,"+ base64Data + "'/>";
    return imag;
}