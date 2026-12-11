
import { useState } from 'react';
import Login from './components/Login';
import Register from './components/Register';
import MovieList from './components/MovieList';
import MovieDetails from './components/MovieDetails';
import MovieSessions from './components/MovieSessions';
import SessionManagement from './components/SessionManagement';
import './App.css';

function App() {
    const [isLoggedIn, setIsLoggedIn] = useState(false);
    const [accessToken, setAccessToken] = useState('');
    const [showRegister, setShowRegister] = useState(false);
    const [selectedMovie, setSelectedMovie] = useState(null);

    function handleLoginSuccess(token) {
        setAccessToken(token);
        setIsLoggedIn(true);
    }

    function handleLogout() {
        setIsLoggedIn(false);
        setAccessToken('');
        setSelectedMovie(null);
    }

    if (!isLoggedIn) {
        return (
            <div className="app">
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
            <div className="movie-page">
                <button onClick={handleLogout}>
                    Logout
                </button>

                {selectedMovie ? (
                    <MovieDetails
                        movie={selectedMovie}
                        onBack={() => setSelectedMovie(null)}
                    />
                ) : (
                    <>
                        <MovieList
                            accessToken={accessToken}
                            onSelectMovie={setSelectedMovie}
                        />

                        <MovieSessions />

                        <SessionManagement accessToken={accessToken} />
                    </>
                )}
            </div>
        </div>
    );
}

export default App;
