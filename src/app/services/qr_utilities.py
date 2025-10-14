import qrcode

def generate_png_qr(data):
    # Create a QR code object
    qr = qrcode.QRCode(
        version=1,  # Controls the size of the QR Code. 1 is the smallest, 40 is the largest.
        error_correction=qrcode.constants.ERROR_CORRECT_L,  # Error correction level (L, M, Q, H)
        box_size=10,  # Size of each box (pixel) in the QR code
        border=1,  # Size of the border around the QR code
    )

    # Add data to the QR code
    qr.add_data(data)
    qr.make(fit=True)

    # Create an image from the QR code
    img = qr.make_image(fill_color="black", back_color="white")
    img.save("sleeper_web_QR.png")
    return img