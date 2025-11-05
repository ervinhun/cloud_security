import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';

interface Image {
    id: number;
    key: string;
    timestamp: string;
}

function ImageList() {
    const [images, setImages] = useState<Image[]>([]);

    useEffect(() => {
        const fetchImages = async () => {
            try {
                const response = await fetch('/api/Images');
                if (response.ok) {
                    const data = await response.json();
                    setImages(data);
                }
            } catch (error) {
                console.error('Error fetching images:', error);
            }
        };

        fetchImages();
    }, []);

    return (
        <div>
            <h2>Uploaded Images</h2>
            <ul>
                {images.map((image) => (
                    <li key={image.id}>
                        <Link to={`/images/${image.key}`}>{image.key}</Link> - {new Date(image.timestamp).toLocaleString()}
                    </li>
                ))}
            </ul>
        </div>
    );
}

export default ImageList;
