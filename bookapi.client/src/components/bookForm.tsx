import { useEffect, useState } from 'react';

export type BookFormValue = {
    title: string;
    author: string;
    publishDate: string;
};

type BookFormProps = {
    title: string;
    initialValue: BookFormValue;
    submitText: string;
    loading?: boolean;
    onSubmit: (value: BookFormValue) => Promise<void>;
    onCancel: () => void;
};

export function BookForm({
    title,
    initialValue,
    submitText,
    loading = false,
    onSubmit,
    onCancel,
}: BookFormProps) {
    const [value, setValue] = useState<BookFormValue>(initialValue);

    useEffect(() => {
        setValue(initialValue);
    }, [initialValue]);

    return (
        <div className="card shadow-sm">
            <div className="card-body">
                <h2 className="h4 mb-3">{title}</h2>

                <form
                    onSubmit={async (e) => {
                        e.preventDefault();
                        await onSubmit(value);
                    }}
                >
                    <div className="mb-3">
                        <label className="form-label">Title</label>
                        <input
                            className="form-control"
                            value={value.title}
                            onChange={(e) => setValue((v) => ({ ...v, title: e.target.value }))}
                            required
                        />
                    </div>

                    <div className="mb-3">
                        <label className="form-label">Author</label>
                        <input
                            className="form-control"
                            value={value.author}
                            onChange={(e) => setValue((v) => ({ ...v, author: e.target.value }))}
                            required
                        />
                    </div>

                    <div className="mb-4">
                        <label className="form-label">Publish Date</label>
                        <input
                            type="date"
                            className="form-control"
                            value={value.publishDate}
                            onChange={(e) => setValue((v) => ({ ...v, publishDate: e.target.value }))}
                            required
                        />
                    </div>

                    <div className="d-flex gap-2">
                        <button className="btn btn-primary" type="submit" disabled={loading}>
                            {loading ? 'Saving...' : submitText}
                        </button>
                        <button className="btn btn-outline-secondary" type="button" onClick={onCancel}>
                            Back
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
}