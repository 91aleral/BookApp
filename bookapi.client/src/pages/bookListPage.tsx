import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { BookList } from '../components/bookList.tsx';
import { deleteBook, getBooks, type Book } from '../clients/bookClient.ts';

const API_STARTUP_RETRY_DELAY_MS = 1000;
export function BookListPage() {
    const navigate = useNavigate();
    const [books, setBooks] = useState<Book[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);

    async function load() {
        setLoading(true);
        setError(null);
        try {
            setBooks(await getBooks());
        } catch (e) {
            setError((e as Error).message);
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        let cancelled = false;

        async function loadUntilApiReady() {
            setLoading(true);
            setError(null);

            while (!cancelled) {
                try {
                    const data = await getBooks();
                    if (cancelled) return;
                    setBooks(data);
                    setLoading(false);
                    return;
                } catch {
                    await new Promise((resolve) =>
                        setTimeout(resolve, API_STARTUP_RETRY_DELAY_MS),
                    );
                }
            }
        }

        void loadUntilApiReady();

        return () => {
            cancelled = true;
        };
    }, []);

    async function handleDelete(id: string) {
        if (!confirm('Delete this book?')) return;
        try {
            await deleteBook(id);
            await load();
        } catch (e) {
            setError((e as Error).message);
        }
    }

    return (
        <>
            {error && <div className="alert alert-danger">{error}</div>}
            {loading && <div className="alert alert-info">Loading...</div>}
            <BookList
                books={books}
                onCreate={() => navigate('/books/new')}
                onOpen={(id) => navigate(`/books/${id}`)}
                onDelete={(id) => void handleDelete(id)}
            />
        </>
    );
}