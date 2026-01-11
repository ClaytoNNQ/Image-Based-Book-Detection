import cv2
import os
import tempfile

def run_crop(image_path, center_x, center_y, width, height):
    image = cv2.imread(image_path)
    if image is None:
        raise ValueError("Image could not be loaded")

    center_x = float(center_x)
    center_y = float(center_y)
    width = float(width)
    height = float(height)

    x_start = int(center_x - width / 2)
    y_start = int(center_y - height / 2)
    x_end = int(center_x + width / 2)
    y_end = int(center_y + height / 2)

    x_start = max(0, x_start)
    y_start = max(0, y_start)
    x_end = min(image.shape[1], x_end)
    y_end = min(image.shape[0], y_end)

    if x_end <= x_start or y_end <= y_start:
        raise ValueError("Invalid crop region")

    cropped_image = image[y_start:y_end, x_start:x_end]

    temp_dir = tempfile.gettempdir()
    output_path = os.path.join(
        temp_dir,
        f"cropped_image_{os.urandom(4).hex()}.jpg"
    )

    cv2.imwrite(output_path, cropped_image)
    return output_path
