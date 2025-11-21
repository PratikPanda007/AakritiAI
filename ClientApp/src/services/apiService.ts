export async function callBackendGenerateAPI(prompt: string, images: UploadedImage[]) {
    const formData = new FormData();
    formData.append("prompt", prompt);

    images.forEach((img, index) => {
        if (img.file) formData.append(`image${index}`, img.file);
    });

    const response = await fetch("https://localhost:7212/api/Generate", {
        method: "POST",
        body: formData
    });

    if (!response.ok) {
        throw new Error(`Backend error: ${response.statusText}`);
    }

    const data = await response.json();
    return data.imageUrl; // assuming backend returns { imageUrl: "data:image/png;base64,..." }
}
