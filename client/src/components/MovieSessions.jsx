
import { useEffect, useMemo, useState } from 'react';
import { getUpcomingSessions } from '../services/api';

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

function MovieSessions() {
    const [sessions, setSessions] = useState([]);
    const [selectedDate, setSelectedDate] = useState('');
    const [maxPrice, setMaxPrice] = useState('');
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    async function loadSessions() {
        try {
            setLoading(true);
            setError('');

            const data = await getUpcomingSessions();
            setSessions(data);
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        loadSessions();
    }, []);

    const filteredSessions = useMemo(() => {
        return sessions
            .filter(session => {
                if (selectedDate) {
                    const sessionDate = new Intl.DateTimeFormat('en-CA', {
                        timeZone: 'Europe/Warsaw',
                        year: 'numeric',
                        month: '2-digit',
                        day: '2-digit'
                    }).format(new Date(session.startsAt));

                    if (sessionDate !== selectedDate) {
                        return false;
                    }
                }

                if (
                    maxPrice !== '' &&
                    session.price > Number(maxPrice)
                ) {
                    return false;
                }

                return true;
            })
            .sort(
                (a, b) =>
                    new Date(a.startsAt) - new Date(b.startsAt)
            );
    }, [sessions, selectedDate, maxPrice]);

    if (loading) {
        return <p>Loading sessions...</p>;
    }

    return (
        <section className="sessions-section">
            <h1>Movie Schedule</h1>

            <div className="session-filters">
                <div>
                    <label htmlFor="session-date">
                        Filter by date
                    </label>

                    <input
                        id="session-date"
                        type="date"
                        value={selectedDate}
                        onChange={event =>
                            setSelectedDate(event.target.value)
                        }
                    />
                </div>

                <div>
                    <label htmlFor="max-price">
                        Maximum price (PLN)
                    </label>

                    <input
                        id="max-price"
                        type="number"
                        min="0"
                        placeholder="Any price"
                        value={maxPrice}
                        onChange={event =>
                            setMaxPrice(event.target.value)
                        }
                    />
                </div>

                <button
                    type="button"
                    onClick={() => {
                        setSelectedDate('');
                        setMaxPrice('');
                    }}
                >
                    Clear filters
                </button>
            </div>

            {error && (
                <p className="error-message">{error}</p>
            )}

            {!error && filteredSessions.length === 0 ? (
                <p>No upcoming sessions found.</p>
            ) : (
                <div className="sessions-grid">
                    {filteredSessions.map(session => (
                        <div
                            className="session-card"
                            key={session.id}
                        >
                            <h2>{session.movieName}</h2>

                            <p>
                                <strong>Date and time:</strong>{' '}
                                {formatDateTime(session.startsAt)}
                            </p>

                            <p>
                                <strong>Hall:</strong>{' '}
                                {session.hallName}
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

            <p className="timezone-note">
                All session times are displayed in Warsaw time.
            </p>
        </section>
    );
}

export default MovieSessions;
