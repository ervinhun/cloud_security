import { BrowserRouter as Router, Routes, Route, Link } from 'react-router-dom';
import ImageUpload from './ImageUpload';
import ImageList from './ImageList';
import ImageView from './ImageView';
import './App.css';

function App() {
    return (
        <Router>
            <div>
                <nav>
                    <ul>
                        <li>
                            <Link to="/">Home</Link>
                        </li>
                        <li>
                            <Link to="/upload">Upload</Link>
                        </li>
                    </ul>
                </nav>

                <hr />

                <Routes>
                    <Route path="/" element={<ImageList />} />
                    <Route path="/upload" element={<ImageUpload />} />
                    <Route path="/images/:id" element={<ImageView />} />
                </Routes>
            </div>
        </Router>
    );
}

export default App;
