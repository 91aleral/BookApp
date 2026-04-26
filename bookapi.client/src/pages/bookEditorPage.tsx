import { useEffect, useMemo, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import {
    createBook,
    getBookById,
    updateBook,
} from '../clients/bookClient.ts';
import { BookForm, type BookFormValue } from '../components/bookForm.tsx';

const emptyForm: BookFormValue = {
    title: '',
    author: '',
    publishDate: '',
};

export function BookEditorPage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const isEdit = useMemo(() => Boolean(id), [id]);

    const [initialValue, setInitialValue] = useState<BookFormValue>(emptyForm);
    const [loading, setLoading] = useState(false);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (!id) {
            setInitialValue(emptyForm);
            return;
        }

        setLoading(true);
        setError(null);

        getBookById(id)
            .then((book) =>
                setInitialValue({
                    title: book.title,
                    author: book.author,
                    publishDate: book.publishDate,
                }),
            )
            .catch((e) => setError((e as Error).message))
            .finally(() => setLoading(false));
    }, [id]);

    async function handleSubmit(value: BookFormValue) {
        setBusy(true);
        setError(null);

        try {
            if (id) {
                await updateBook(id, { ...value });
            } else {
                await createBook({ ...value });
            }
            navigate('/books');
        } catch (e) {
            setError((e as Error).message);
        } finally {
            setBusy(false);
        }
    }

    return (
        <>
            {error && <div className="alert alert-danger">{error}</div>}
            {loading ? (
                <div className="alert alert-info">Loading book...</div>
            ) : (
                <BookForm
                    title={isEdit ? 'Edit Book' : 'Create Book'}
                    initialValue={initialValue}
                    submitText={isEdit ? 'Update' : 'Create'}
                    loading={busy}
                    onSubmit={handleSubmit}
                    onCancel={() => navigate('/books')}
                />
            )}
        </>
    );
}