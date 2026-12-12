
import { useState } from 'react';
import Login from './components/Login';
import Register from './components/Register';
import MovieDetails from './components/MovieDetails';
import MovieSessions from './components/MovieSessions';
import SessionManagement from './components/SessionManagement';
import SubscriptionPlans from './components/SubscriptionPlans';
import AccessibleMovies from './components/AccessibleMovies';
import './App.css';

function App() {
    const [isLoggedIn, setIsLoggedIn] = useState(false);
    const [accessToken, setAccessToken] = useState('');
    const [showRegister, setShowRegister] = useState(false);
    const [selectedMovie, setSelectedMovie] = useState(null);
    const [showSubscriptions, setShowSubscriptions] = useState(false);
    const [showProfileNotice, setShowProfileNotice] = useState(false);

    function handleLoginSuccess(token) {
        setAccessToken(token);
        setIsLoggedIn(true);
    }

    function handleLogout() {
        setIsLoggedIn(false);
        setAccessToken('');
        setSelectedMovie(null);
        setShowSubscriptions(false);
        setShowProfileNotice(false);
    }

    function goHome() {
        setShowSubscriptions(false);
        setSelectedMovie(null);
        setShowProfileNotice(false);
    }

    if (!isLoggedIn) {
        return (
            <div className="app auth-app">
                <div className="auth-background">
                    <div className="auth-glow auth-glow-one"></div>
                    <div className="auth-glow auth-glow-two"></div>
                </div>

                <div className="auth-brand">
                    <span className="brand-icon">C</span>
                    <span>CINEMORA</span>
                </div>

                {showRegister ? (
                    <Register
                        onSwitchToLogin={() => setShowRegister(false)}
                    />
                ) : (
                    <Login
                        onLoginSuccess={handleLoginSuccess}
                        onSwitchToRegister={() => setShowRegister(true)}
                    />
                )}
            </div>
        );
    }

    return (
        <div className="app movie-app">
            <header className="main-header">
                <button
                    className="header-brand brand-home-button"
                    onClick={goHome}
                    aria-label="CINEMORA home"
                >
                    <span className="brand-icon">C</span>
                    <span className="brand-name">CINEMORA</span>
                </button>

                <nav className="main-navigation">
                    <button
                        className={!showSubscriptions && !selectedMovie ? 'nav-link active' : 'nav-link'}
                        onClick={goHome}
                    >
                        Discover
                    </button>

                    <button
                        className={showSubscriptions ? 'nav-link active' : 'nav-link'}
                        onClick={() => {
                            setShowSubscriptions(true);
                            setSelectedMovie(null);
                            setShowProfileNotice(false);
                        }}
                    >
                        Subscriptions
                    </button>
                </nav>

                <div className="header-actions">
                    <button
                        className="user-indicator profile-trigger"
                        onClick={() => setShowProfileNotice(true)}
                    >
                        <span className="user-avatar">U</span>
                        <span className="user-label">My Account</span>
                    </button>

                    <button className="logout-button" onClick={handleLogout}>
                        Logout
                    </button>
                </div>
            </header>

            <main className="main-content">
                {showSubscriptions ? (
                    <SubscriptionPlans accessToken={accessToken} />
                ) : selectedMovie ? (
                    <MovieDetails
                        movie={selectedMovie}
                        onBack={() => setSelectedMovie(null)}
                        accessToken={accessToken}
                    />
                ) : (
                    <>
                        <AccessibleMovies
                            accessToken={accessToken}
                            onSelectMovie={setSelectedMovie}
                        />

                        <MovieSessions />

                        <SessionManagement accessToken={accessToken} />
                    </>
                )}
            </main>

            <footer className="main-footer">
                <div className="footer-brand">CINEMORA</div>
                <p>Your cinema. Your experience.</p>
                <span>© 2026 CINEMORA</span>
            </footer>

            {showProfileNotice && (
                <div
                    className="profile-modal-backdrop"
                    onClick={() => setShowProfileNotice(false)}
                >
                    <section
                        className="profile-modal"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="profile-modal-title"
                        onClick={(event) => event.stopPropagation()}
                    >
                        <button
                            className="profile-modal-close"
                            onClick={() => setShowProfileNotice(false)}
                            aria-label="Close profile window"
                        >
                            ×
                        </button>

                        <div className="profile-modal-avatar">U</div>

                        <span className="eyebrow">PERSONAL SPACE</span>
                        <h2 id="profile-modal-title">Your profile</h2>

                        <div className="profile-coming-soon">
                            <span className="coming-soon-icon">✦</span>
                            <h3>Coming soon</h3>
                            <p>
                                Your personal profile is being prepared.
                                Soon you'll be able to manage your account,
                                preferences and cinema experience here.
                            </p>
                            <span className="coming-soon-status">
                                UNDER DEVELOPMENT
                            </span>
                        </div>

                        <button
                            className="profile-modal-button"
                            onClick={() => setShowProfileNotice(false)}
                        >
                            Got it
                        </button>
                    </section>
                </div>
            )}
        </div>
    );
}

export default App;
