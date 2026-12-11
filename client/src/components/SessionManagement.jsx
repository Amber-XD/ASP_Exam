
import { useEffect, useState } from 'react';
import {
    getMovies,
    getUpcomingSessions,
    createMovieSession,
    updateMovieSession,
    deleteMovieSession
} from '../services/api';

const emptyForm = {
    movieId: '',
    startsAt: '',
    hallName: '',
    price: '',
    availableSeats: ''
};

function SessionManagement({ accessToken }) {
    const [movies, setMovies] = useState([]);
    const [sessions, setSessions] = useState([]);
    const [formData, setFormData] = useState(emptyForm);
    const [editingId, setEditingId] = useState(null);

    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState('');
    const [success, setSuccess] = useState('');

    async function loadData() {
        try {
            setLoading(true);
            setError('');

            const [moviesData, sessionsData] = await Promise.all([
                getMovies(accessToken),
                getUpcomingSessions()
            ]);

            setMovies(moviesData);
            setSessions(sessionsData);
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        loadData();
    }, [accessToken]);

    function handleChange(event) {
        const { name, value } = event.target;

        setFormData(current => ({
            ...current,
            [name]: value
        }));
    }

    function resetForm() {
        setFormData(emptyForm);
        setEditingId(null);
    }

    function handleEdit(session) {
        setEditingId(session.id);

        setFormData({
            movieId: String(session.movieId),
            startsAt: new Date(session.startsAt)
                .toISOString()
                .slice(0, 16),
            hallName: session.hallName,
            price: String(session.price),
            availableSeats: String(session.availableSeats)
        });

        setError('');
        setSuccess('');
    }

    async function handleSubmit(event) {
        event.preventDefault();

        try {
            setSaving(true);
            setError('');
            setSuccess('');

            const sessionData = {
                movieId: Number(formData.movieId),
                startsAt: new Date(formData.startsAt).toISOString(),
                hallName: formData.hallName.trim(),
                price: Number(formData.price),
                availableSeats: Number(formData.availableSeats)
            };

            if (editingId !== null) {
                await updateMovieSession(editingId, sessionData);
                setSuccess('Session updated successfully.');
            } else {
                await createMovieSession(sessionData);
                setSuccess('Session created successfully.');
            }

            resetForm();
            await loadData();
        } catch (err) {
            setError(err.message);
        } finally {
            setSaving(false);
        }
    }

    async function handleDelete(id) {
        const confirmed = window.confirm(
            'Are you sure you want to delete this session?'
        );

        if (!confirmed) return;

        try {
            setError('');
            setSuccess('');

            await deleteMovieSession(id);

            setSessions(current =>
                current.filter(session => session.id !== id)
            );

            setSuccess('Session deleted successfully.');

            if (editingId === id) {
                resetForm();
            }
        } catch (err) {
            setError(err.message);
        }
    }

    if (loading) {
        return <p>Loading session management...</p>;
    }

    return (
        <section className="session-management">
            <h1>Session Management</h1>

            <form
                className="session-form"
                onSubmit={handleSubmit}
            >
                <h2>
                    {editingId !== null
                        ? 'Edit Session'
                        : 'Create New Session'}
                </h2>

                <label htmlFor="movieId">Movie</label>

                <select
                    id="movieId"
                    name="movieId"
                    value={formData.movieId}
                    onChange={handleChange}
                    required
                >
                    <option value="">Select a movie</option>

                    {movies.map(movie => (
                        <option
                            key={movie.id}
                            value={movie.id}
                        >
                            {movie.name}
                        </option>
                    ))}
                </select>

                <label htmlFor="startsAt">Date and time</label>

                <input
                    id="startsAt"
                    name="startsAt"
                    type="datetime-local"
                    value={formData.startsAt}
                    onChange={handleChange}
                    required
                />

                <label htmlFor="hallName">Hall name</label>

                <input
                    id="hallName"
                    name="hallName"
                    value={formData.hallName}
                    onChange={handleChange}
                    placeholder="Hall 1"
                    required
                />

                <label htmlFor="price">Price (PLN)</label>

                <input
                    id="price"
                    name="price"
                    type="number"
                    min="0"
                    step="0.01"
                    value={formData.price}
                    onChange={handleChange}
                    required
                />

                <label htmlFor="availableSeats">
                    Available seats
                </label>

                <input
                    id="availableSeats"
                    name="availableSeats"
                    type="number"
                    min="0"
                    step="1"
                    value={formData.availableSeats}
                    onChange={handleChange}
                    required
                />

                {error && (
                    <p className="error-message">{error}</p>
                )}

                {success && (
                    <p className="success-message">{success}</p>
                )}

                <button type="submit" disabled={saving}>
                    {saving
                        ? 'Saving...'
                        : editingId !== null
                            ? 'Update Session'
                            : 'Create Session'}
                </button>

                {editingId !== null && (
                    <button
                        type="button"
                        onClick={resetForm}
                    >
                        Cancel Editing
                    </button>
                )}
            </form>

            <h2>Existing Upcoming Sessions</h2>

            {sessions.length === 0 ? (
                <p>No upcoming sessions.</p>
            ) : (
                <div className="sessions-grid">
                    {sessions.map(session => (
                        <div
                            className="session-card"
                            key={session.id}
                        >
                            <h3>{session.movieName}</h3>

                            <p>
                                {new Intl.DateTimeFormat('uk-UA', {
                                    timeZone: 'Europe/Warsaw',
                                    dateStyle: 'short',
                                    timeStyle: 'short'
                                }).format(new Date(session.startsAt))}
                            </p>

                            <p>Hall: {session.hallName}</p>
                            <p>Price: {session.price} PLN</p>
                            <p>Seats: {session.availableSeats}</p>

                            <div className="session-actions">
                                <button
                                    type="button"
                                    onClick={() => handleEdit(session)}
                                >
                                    Edit
                                </button>

                                <button
                                    type="button"
                                    className="session-delete-button"
                                    onClick={() => handleDelete(session.id)}
                                >
                                    Delete
                                </button>
                            </div>
                        </div>
                    ))}
                </div>
            )}
        </section>
    );
}

export default SessionManagement;
    