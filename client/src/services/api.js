
const API_URL = 'https://localhost:7178/api';

async function handleResponse(response) {
    const text = await response.text();

    let data;

    try {
        data = text ? JSON.parse(text) : null;
    } catch {
        data = text;
    }

    if (!response.ok) {
        if (Array.isArray(data)) {
            throw new Error(
                data.map(error =>
                    error.errorMessage ||
                    error.ErrorMessage ||
                    JSON.stringify(error)
                ).join('\n')
            );
        }

        if (data && typeof data === 'object') {
            throw new Error(
                data.message ||
                data.title ||
                data.errors
                    ? JSON.stringify(
                        data.errors || data.message || data.title
                    )
                    : 'Request failed'
            );
        }

        throw new Error(data || 'Request failed');
    }

    return data;
}

// AUTH

export async function loginUser(userData) {
    const response = await fetch(`${API_URL}/Auth/login`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(userData)
    });

    return await handleResponse(response);
}

export async function registerUser(userData) {
    const response = await fetch(`${API_URL}/Auth/register`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(userData)
    });

    return await handleResponse(response);
}

// MOVIES

export async function getMovies(accessToken) {
    const response = await fetch(`${API_URL}/Movie`, {
        method: 'GET',
        headers: {
            'Authorization': `Bearer ${accessToken}`
        }
    });

    return await handleResponse(response);
}

export async function addMovie(movieData, accessToken) {
    const response = await fetch(`${API_URL}/Movie`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${accessToken}`
        },
        body: JSON.stringify(movieData)
    });

    return await handleResponse(response);
}

export async function deleteMovie(id, accessToken) {
    const response = await fetch(`${API_URL}/Movie/${id}`, {
        method: 'DELETE',
        headers: {
            'Authorization': `Bearer ${accessToken}`
        }
    });

    return await handleResponse(response);
}

// MOVIE SESSIONS

// Get all upcoming sessions
export async function getUpcomingSessions() {
    const response = await fetch(`${API_URL}/MovieSession`);

    return await handleResponse(response);
}

// SUBSCRIPTIONS

// Get available subscription plans
export async function getSubscriptionPlans() {
    const response = await fetch(`${API_URL}/Subscription/plans`);

    return await handleResponse(response);
}

// Get current user's subscription
export async function getMySubscription(accessToken) {
    const response = await fetch(`${API_URL}/Subscription/me`, {
        headers: {
            'Authorization': `Bearer ${accessToken}`
        }
    });

    return await handleResponse(response);
}

// Get movies accessible with current subscription
export async function getAccessibleMovies(accessToken) {
    const response = await fetch(`${API_URL}/Subscription/movies`, {
        headers: {
            'Authorization': `Bearer ${accessToken}`
        }
    });

    return await handleResponse(response);
}

// Get movie watch URL if user has access
export async function getMovieWatchUrl(movieId, accessToken) {
    const response = await fetch(
        `${API_URL}/Subscription/movies/${movieId}/watch`,
        {
            headers: {
                'Authorization': `Bearer ${accessToken}`
            }
        }
    );

    return await handleResponse(response);
}

// Create Stripe Checkout session
export async function createCheckoutSession(subscriptionPlanId, accessToken) {
    const response = await fetch(`${API_URL}/Subscription/checkout`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${accessToken}`
        },
        body: JSON.stringify({ subscriptionPlanId })
    });

    return await handleResponse(response);
}

// Get upcoming sessions for a specific movie
export async function getUpcomingSessionsByMovieId(movieId) {
    const response = await fetch(
        `${API_URL}/MovieSession/movie/${movieId}`
    );

    return await handleResponse(response);
}

// Get session by ID
export async function getMovieSessionById(id) {
    const response = await fetch(
        `${API_URL}/MovieSession/${id}`
    );

    return await handleResponse(response);
}

// Create session
export async function createMovieSession(sessionData) {
    const response = await fetch(`${API_URL}/MovieSession`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(sessionData)
    });

    return await handleResponse(response);
}

// Update session
export async function updateMovieSession(id, sessionData) {
    const response = await fetch(`${API_URL}/MovieSession/${id}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(sessionData)
    });

    return await handleResponse(response);
}

// Delete session
export async function deleteMovieSession(id) {
    const response = await fetch(`${API_URL}/MovieSession/${id}`, {
        method: 'DELETE'
    });

    return await handleResponse(response);
}
