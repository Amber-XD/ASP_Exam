
import { useEffect, useState } from 'react';
import {
    getUpcomingSessionsByMovieId,
    getMovieWatchUrl
} from '../services/api';

function MovieDetails({ movie, onBack, accessToken }) {
    const [sessions, setSessions] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    const [watchUrl, setWatchUrl] = useState('');
    const [watchLoading, setWatchLoading] = useState(false);
    const [watchError, setWatchError] = useState('');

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

    async function handleWatch() {
        try {
            setWatchLoading(true);
            setWatchError('');
            setWatchUrl('');

            const result = await getMovieWatchUrl(
                movie.id,
                accessToken
            );

            setWatchUrl(result.movieUrl);
        } catch (err) {
            setWatchError(err.message);
        } finally {
            setWatchLoading(false);
        }
    }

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
            <button
                className="back-to-movies-button"
                onClick={onBack}
            >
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

                    <button
                        className="watch-movie-button"
                        onClick={handleWatch}
                        disabled={watchLoading}
                    >
                        {watchLoading ? 'Checking access...' : 'Watch Movie'}
                    </button>

                    {watchError && (
                        <p className="error-message">{watchError}</p>
                    )}

                    {watchUrl && (
                        <div className="movie-player">
                            <h2>Watch {movie.name}</h2>
                                        
                            <video
                                controls
                                width="100%"
                                style={{ maxWidth: '800px' }}
                            >
                                <source src={watchUrl} type="video/mp4" />
                                Your browser does not support video playback.
                            </video>
                        </div>
                    )}
                    {!watchLoading && !watchError &&
                        watchUrl === '' && (
                            <p>
                                Click Watch Movie to check your subscription access.
                            </p>
                        )}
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
