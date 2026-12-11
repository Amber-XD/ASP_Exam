
import { useEffect, useState } from 'react';
import { getUpcomingSessionsByMovieId } from '../services/api';

function MovieDetails({ movie, onBack }) {
    const [sessions, setSessions] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        async function loadSessions() {
            try {
                setLoading(true);
                setError('');

                const data = await getUpcomingSessionsByMovieId(movie.id);
                setSessions(data);
            } catch (err) {
                setError(err.message);
            } finally {
                setLoading(false);
            }
        }

        loadSessions();
    }, [movie.id]);

    function formatDateTime(value) {
        return new Intl.DateTimeFormat('uk-UA', {
            timeZone: 'Europe/Warsaw',
            day: '2-digit',
            month: '2-digit',
            year: 'numeric',
            hour: '2-digit',
            minute: '2-digit'
        }).format(new Date(value));
    }

    return (
        <div className="movie-details">
            <button onClick={onBack}>
                ← Back to Movies
            </button>

            <div className="movie-details-content">
                {movie.posterUrl && (
                    <img
                        src={movie.posterUrl}
                        alt={movie.name}
                        className="movie-details-poster"
                    />
                )}

                <div>
                    <h1>{movie.name}</h1>
                    <p>{movie.description}</p>

                    <p><strong>Genre:</strong> {movie.genre}</p>
                    <p><strong>Release year:</strong> {movie.releaseYear}</p>
                    <p><strong>Country:</strong> {movie.country}</p>
                    <p><strong>Director:</strong> {movie.director}</p>
                </div>
            </div>

            <section className="movie-detail-sessions">
                <h2>Upcoming Sessions</h2>

                {loading ? (
                    <p>Loading sessions...</p>
                ) : error ? (
                    <p className="error-message">{error}</p>
                ) : sessions.length === 0 ? (
                    <p>No upcoming sessions for this movie.</p>
                ) : (
                    <div className="sessions-grid">
                        {sessions.map(session => (
                            <div className="session-card" key={session.id}>
                                <h3>{session.hallName}</h3>

                                <p>
                                    <strong>Date and time:</strong>{' '}
                                    {formatDateTime(session.startsAt)}
                                </p>

                                <p>
                                    <strong>Price:</strong>{' '}
                                    {Number(session.price).toFixed(2)} PLN
                                </p>

                                <p>
                                    <strong>Available seats:</strong>{' '}
                                    {session.availableSeats}
                                </p>
                            </div>
                        ))}
                    </div>
                )}
            </section>
        </div>
    );
}

export default MovieDetails;
