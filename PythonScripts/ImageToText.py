import sys
import cv2
import sys
import pytesseract

image_path = sys.argv[1]

def image_to_text(image_path):

    image = cv2.imread(image_path)
    gray = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY)
    kernel_size = (5, 5)
    blur = cv2.blur(gray, kernel_size)
    text = pytesseract.image_to_string(blur, lang="tur")
    return text

if __name__ == "__main__":    
    print(image_to_text(image_path))
