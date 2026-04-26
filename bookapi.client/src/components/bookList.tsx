import type { Book } from '../clients/bookClient.ts';

type BookListProps = {
    books: Book[];
    onCreate: () => void;
    onOpen: (id: string) => void;
    onDelete: (id: string) => void;
};

export function BookList({ books, onCreate, onOpen, onDelete }: BookListProps) {
    return (
        <div className="card shadow-sm">
            <div className="card-body">
                <div className="d-flex justify-content-between align-items-center mb-3">
                    <h2 className="h4 mb-0">Books</h2>
                    <button className="btn btn-primary" onClick={onCreate}>
                        New Book
                    </button>
                </div>

                <div className="table-responsive">
                    <table className="table table-hover align-middle mb-0">
                        <thead>
                            <tr>
                                <th>Title</th>
                                <th>Author</th>
                                <th>Publish Date</th>
                                <th className="text-end">Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            {books.map((book) => (
                                <tr key={book.id}>
                                    <td>
                                        <button
                                            className="btn btn-link p-0"
                                            onClick={() => onOpen(book.id)}
                                        >
                                            {book.title}
                                        </button>
                                    </td>
                                    <td>{book.author}</td>
                                    <td>{book.publishDate}</td>
                                    <td className="text-end">
                                        <button
                                            className="btn btn-sm btn-outline-secondary me-2"
                                            onClick={() => onOpen(book.id)}
                                        >
                                            Open
                                        </button>
                                        <button
                                            className="btn btn-sm btn-outline-danger"
                                            onClick={() => onDelete(book.id)}
                                        >
                                            Delete
                                        </button>
                                    </td>
                                </tr>
                            ))}
                            {books.length === 0 && (
                                <tr>
                                    <td colSpan={4} className="text-muted text-center py-4">
                                        No books found.
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    );
}