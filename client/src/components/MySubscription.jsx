
function MySubscription({ subscription }) {
    if (!subscription) {
        return null;
    }

    const isActive = subscription.isActive;
    const planName = subscription.planName || 'Free';
    const tier = subscription.tier || 'Free';

    const expirationDate = isActive
        ? new Date(subscription.endsAtUtc).toLocaleDateString('en-GB', {
            day: '2-digit',
            month: 'short',
            year: 'numeric'
        })
        : 'No expiration';

    const expirationTime = isActive
        ? new Date(subscription.endsAtUtc).toLocaleTimeString('en-GB', {
            hour: '2-digit',
            minute: '2-digit'
        })
        : '';

    return (
        <section className="my-subscription">
            <div className="subscription-section-heading">
                <div>
                    <span className="subscription-eyebrow">
                        YOUR MEMBERSHIP
                    </span>
                    <h2>My Subscription</h2>
                </div>

                <span className="subscription-account-label">
                    CINEMORA ACCOUNT
                </span>
            </div>

            <div className={`membership-card ${tier.toLowerCase()} ${!isActive ? 'inactive' : ''}`}>
                <div className="membership-card-glow"></div>

                <div className="membership-card-content">
                    <div className="membership-card-top">
                        <div className="membership-brand">
                            <span className="membership-crown">♛</span>
                            <span>CINEMORA</span>
                        </div>

                        <span className={`membership-status ${isActive ? 'active' : 'free'}`}>
                            <span className="status-dot"></span>
                            {isActive ? 'ACTIVE' : 'FREE PLAN'}
                        </span>
                    </div>

                    <div className="membership-main">
                        <span className="membership-label">
                            YOUR CURRENT PLAN
                        </span>

                        <h3>{planName.toUpperCase()}</h3>

                        <p>
                            {isActive
                                ? 'Your all-access cinema experience.'
                                : 'Enjoy a selection of movies on CINEMORA.'}
                        </p>
                    </div>

                    <div className="membership-divider"></div>

                    <div className="membership-card-bottom">
                        <div className="membership-detail">
                            <span>SUBSCRIPTION TIER</span>
                            <strong>{tier}</strong>
                        </div>

                        <div className="membership-detail">
                            <span>{isActive ? 'VALID UNTIL' : 'VALIDITY'}</span>
                            <strong>{expirationDate}</strong>
                            {expirationTime && (
                                <small>{expirationTime}</small>
                            )}
                        </div>
                    </div>

                    <div className="membership-card-footer">
                        <span>
                            {isActive
                                ? '✦  All movies included in your plan'
                                : '✦  Upgrade to unlock more movies'}
                        </span>

                        <span className="membership-card-symbol">C</span>
                    </div>
                </div>
            </div>
        </section>
    );
}

export default MySubscription;
