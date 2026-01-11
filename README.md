# 📚 Image-Based Book Detection ⭐

Detect books from images using computer vision and retrieve detailed book information automatically.

This project allows users to **upload an image or take a photo of a book cover via the web**, detect the book from its front cover, extract identifiers (such as ISBN), and fetch rich metadata about the book from external services.

⭐ Designed for extensibility  
📚 Works with both pretrained and custom-trained models

---

## ✨ Project Overview

The main goal of this project is to:

- Upload or capture an image of a **book cover**
- Detect the book using an **object detection model**
- Search the detected book on **Amazon (amazon.com & amazon.com.tr)**
- Extract the **ISBN number from the URL**
- Retrieve detailed book information using **Open Library**

---

## 🧠 Book Detection Model (Roboflow)

This project uses **Roboflow** for book detection, but it is **not mandatory**.

You may:
- Use the recommended pretrained model
- Train your **own custom model**
- Replace Roboflow entirely with another detection system

### ⭐ Recommended Dataset / Model
📚 **Book Detection Models**
🔗 https://universe.roboflow.com/bukuaok/book-models-ww1pt

```json
"RoboflowApiKey": "YOUR_ROBOFLOW_API_KEY",
"RoboflowModel": "your-model-name/version"
