import { useParams } from 'react-router-dom';

function ImageView() {
    const { id } = useParams<{ id: string }>();
    const imageUrl = `/api/Images/${id}`;

    return (
        <div>
            <h2>Image</h2>
            <img src={imageUrl} alt="Uploaded" />
        </div>
    );
}

export default ImageView;
