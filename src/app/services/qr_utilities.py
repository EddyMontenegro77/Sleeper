import qrcode
import io
import base64


def generate_qr_data_uri(data):
    """
    Generate QR code as base64 data URI (no file saved)
    Best for: When you don't need the file on disk
    """
    qr = qrcode.QRCode(
        version=1,
        error_correction=qrcode.constants.ERROR_CORRECT_L,
        box_size=10,
        border=1,
    )

    qr.add_data(data)
    qr.make(fit=True)

    # Create image in memory
    img = qr.make_image(fill_color="black", back_color="white")

    # Convert to base64 data URI
    buffer = io.BytesIO()
    img.save(buffer, format='PNG')
    buffer.seek(0)
    img_base64 = base64.b64encode(buffer.read()).decode()

    return f"data:image/png;base64,{img_base64}"


def generate_qr_file(data, filename="sleeper_web_QR.png"):
    """
    Generate QR code and save to file
    Best for: When you need to keep the file or share it
    """
    qr = qrcode.QRCode(
        version=1,
        error_correction=qrcode.constants.ERROR_CORRECT_L,
        box_size=10,
        border=1,
    )

    qr.add_data(data)
    qr.make(fit=True)

    img = qr.make_image(fill_color="black", back_color="white")
    img.save(filename)

    return filename


def generate_qr_both(data, filename="sleeper_web_QR.png"):
    """
    Generate QR code both as file and data URI
    Best for: When you want both options
    """
    qr = qrcode.QRCode(
        version=1,
        error_correction=qrcode.constants.ERROR_CORRECT_L,
        box_size=10,
        border=1,
    )

    qr.add_data(data)
    qr.make(fit=True)

    img = qr.make_image(fill_color="black", back_color="white")

    # Save to file
    img.save(filename)

    # Also create data URI
    buffer = io.BytesIO()
    img.save(buffer, format='PNG')
    buffer.seek(0)
    img_base64 = base64.b64encode(buffer.read()).decode()
    data_uri = f"data:image/png;base64,{img_base64}"

    return filename, data_uri