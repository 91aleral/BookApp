export type Book = {
    id: string;
    title: string;
    author: string;
    publishDate: string;
};

export type CreateBookRequest = {
    title: string;
    author: string;
    publishDate: string;
};

export type UpdateBookRequest = {
    title: string;
    author: string;
    publishDate: string;
};

type ProblemDetails = {
    status?: number;
    title?: string;
    detail?: string;
};

async function ensureOk(response: Response): Promise<void> {
    if (response.ok) return;

    const contentType = response.headers.get('content-type') ?? '';
    const body = await response.text();
    const status = response.status;

    let problem: ProblemDetails | null = null;

    if (contentType.includes('json') && body) {
        try {
            problem = JSON.parse(body) as ProblemDetails;
        } catch {
            // ignore parse errors
        }
    }

    const title = problem?.title?.trim();
    const detail = problem?.detail?.trim();

    if (title || detail) {
        const message = `Status ${status}: ${title ?? 'Request failed'}.${detail ? ` ${detail}` : ''}`;
        throw new Error(message);
    }

    const fallback = body?.trim() || response.statusText || 'Request failed';
    throw new Error(`Status ${status}: ${fallback}.`);
}

export async function getBooks(): Promise<Book[]> {
    const response = await fetch('/api/books');
    await ensureOk(response);
    return response.json();
}

export async function getBookById(id: string): Promise<Book> {
    const response = await fetch(`/api/books/${id}`);
    await ensureOk(response);
    return response.json();
}

export async function createBook(request: CreateBookRequest): Promise<Book> {
    const response = await fetch('/api/books', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(request),
    });

    await ensureOk(response);
    return response.json();
}

export async function updateBook(id: string, request: UpdateBookRequest): Promise<void> {
    const response = await fetch(`/api/books/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(request),
    });

    await ensureOk(response);
}

export async function deleteBook(id: string): Promise<void> {
    const response = await fetch(`/api/books/${id}`, {
        method: 'DELETE',
    });

    await ensureOk(response);
}