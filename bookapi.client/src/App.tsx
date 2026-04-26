import { Navigate, Route, Routes } from 'react-router-dom';
import { BookListPage } from './pages/bookListPage.tsx';
import { BookEditorPage } from './pages/bookEditorPage.tsx';

function App() {
    return (
        <div className="container py-4">
            <h1 className="mb-4">Book API Client</h1>
            <Routes>
                <Route path="/" element={<Navigate to="/books" replace />} />
                <Route path="/books" element={<BookListPage />} />
                <Route path="/books/new" element={<BookEditorPage />} />
                <Route path="/books/:id" element={<BookEditorPage />} />
            </Routes>
        </div>
    );
}

export default App;