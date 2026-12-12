
import { useEffect, useState } from 'react';
import { getAccessibleMovies } from '../services/api';

function AccessibleMovies({ accessToken, onSelectMovie }) {
    const [movies, setMovies] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        async function loadMovies() {
            try {
                const data = await getAccessibleMovies(accessToken);
                setMovies(data);
            } catch (err) {
                setError(err.message);
            } finally {
                setLoading(false);
            }
        }

        loadMovies();
    }, [accessToken]);

    if (loading) {
        return (
            <div className="catalog-state">
                <div className="loading-spinner"></div>
                <p>Loading your cinema...</p>
            </div>
        );
    }

    if (error) {
        return <p className="error-message">{error}</p>;
    }

    if (movies.length === 0) {
        return (
            <section className="accessible-movies">
                <div className="catalog-heading">
                    <span className="eyebrow">YOUR CINEMA</span>
                    <h1>Discover something great.</h1>
                </div>
                <div className="empty-catalog">
                    <h2>No movies available yet</h2>
                    <p>There are currently no movies available with your subscription.</p>
                </div>
            </section>
        );
    }

    const featuredMovie = movies[0];

    return (
        <section className="accessible-movies">
            <div className="catalog-heading">
                <div>
                    <span className="eyebrow">YOUR PERSONAL CINEMA</span>
                    <h1>Discover your next favorite.</h1>
                    <p>Explore movies available with your subscription.</p>
                </div>

                <div className="catalog-count">
                    <span>{movies.length}</span>
                    <small>{movies.length === 1 ? 'MOVIE' : 'MOVIES'}</small>
                </div>
            </div>

            <div className="featured-movie">
                {featuredMovie.posterUrl && (
                    <img
                        className="featured-backdrop"
                        src={featuredMovie.posterUrl}
                        alt=""
                    />
                )}

                <div className="featured-overlay"></div>

                <div className="featured-content">
                    <span className="featured-label">
                        <span className="featured-dot"></span>
                        FEATURED MOVIE
                    </span>

                    <h2>{featuredMovie.name}</h2>

                    <div className="featured-meta">
                        <span>{featuredMovie.genre || 'Movie'}</span>
                        <span className="meta-separator">•</span>
                        <span>
                            {featuredMovie.requiredSubscriptionTier} access
                        </span>
                    </div>

                    <p className="featured-description">
                        Now available in your CINEMORA library.
                        Discover the story and enjoy your movie experience.
                    </p>

                    <button
                        className="featured-button"
                        onClick={() => onSelectMovie(featuredMovie)}
                    >
                        <span>▶</span>
                        Explore movie
                    </button>
                </div>

                <div className="featured-index">
                    <span>01</span>
                    <span className="featured-index-line"></span>
                    <span>{String(movies.length).padStart(2, '0')}</span>
                </div>
            </div>

            <div className="catalog-section-heading">
                <div>
                    <span className="eyebrow">THE COLLECTION</span>
                    <h2>All movies</h2>
                </div>
                <span className="collection-count">
                    {movies.length} titles
                </span>
            </div>

            <div className="movies-container">
                {movies.map((movie, index) => (
                    <article className="catalog-movie-card" key={movie.id}>
                        <button
                            className="catalog-poster-button"
                            onClick={() => onSelectMovie(movie)}
                            aria-label={`View ${movie.name}`}
                        >
                            {movie.posterUrl ? (
                                <img
                                    className="catalog-poster"
                                    src={movie.posterUrl}
                                    alt={movie.name}
                                    loading="lazy"
                                />
                            ) : (
                                <div className="poster-placeholder">
                                    <span>{movie.name}</span>
                                </div>
                            )}

                            <div className="poster-hover">
                                <span className="poster-play">▶</span>
                                <span>View details</span>
                            </div>
                        </button>

                        <div className="catalog-card-info">
                            <div className="catalog-card-title-row">
                                <h3>{movie.name}</h3>
                                <span className="catalog-card-number">
                                    {String(index + 1).padStart(2, '0')}
                                </span>
                            </div>

                            <p>{movie.genre || 'Movie'}</p>

                            <span className={`tier-label tier-${movie.requiredSubscriptionTier?.toLowerCase()}`}>
                                {movie.requiredSubscriptionTier}
                            </span>
                        </div>
                    </article>
                ))}
            </div>
        </section>
    );
}

export default AccessibleMovies;
