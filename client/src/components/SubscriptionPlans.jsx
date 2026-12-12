
import { useEffect, useState } from 'react';
import {
    getSubscriptionPlans,
    getMySubscription,
    createCheckoutSession
} from '../services/api';
import MySubscription from './MySubscription';

function SubscriptionPlans({ accessToken }) {
    const [plans, setPlans] = useState([]);
    const [subscription, setSubscription] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');
    const [checkoutLoading, setCheckoutLoading] = useState(null);

    useEffect(() => {
        async function loadData() {
            try {
                const [plansData, subscriptionData] = await Promise.all([
                    getSubscriptionPlans(),
                    getMySubscription(accessToken)
                ]);

                setPlans(plansData);
                setSubscription(subscriptionData);
            } catch (err) {
                setError(err.message);
            } finally {
                setLoading(false);
            }
        }

        loadData();
    }, [accessToken]);

    async function handleSubscribe(planId) {
        if (!accessToken) {
            setError('You must log in to subscribe.');
            return;
        }

        try {
            setCheckoutLoading(planId);
            setError('');

            const result = await createCheckoutSession(
                planId,
                accessToken
            );

            window.location.href = result.checkoutUrl;
        } catch (err) {
            setError(err.message);
            setCheckoutLoading(null);
        }
    }

    if (loading) {
        return <p>Loading subscription plans...</p>;
    }

    const currentTier = subscription?.isActive
        ? subscription.tier
        : 'Free';

    const tierOrder = {
        Free: 0,
        Standard: 1,
        Premium: 2
    };

    return (
        <div className="subscription-plans">
            <h2>Subscription Plans</h2>

            <MySubscription
                accessToken={accessToken}
                subscription={subscription}
            />

            {error && <p className="error">{error}</p>}

            <div className="plans-container">
                {plans.map(plan => {
                    const isCurrentPlan = plan.tier === currentTier;
                    const isUpgrade =
                        tierOrder[plan.tier] > tierOrder[currentTier];

                    return (
                        <div
                            className={`plan-card ${isCurrentPlan ? 'current-plan-card' : ''}`}
                            key={plan.id}
                        >
                            <h3>{plan.name}</h3>

                            <p className="plan-tier">{plan.tier}</p>

                            <p className="plan-price">
                                {plan.price === 0
                                    ? 'Free'
                                    : `${plan.price} PLN`}
                            </p>

                            <p>
                                {plan.durationDays === 0
                                    ? 'No expiration'
                                    : `${plan.durationDays} days`}
                            </p>

                            {isCurrentPlan ? (
                                <button disabled className="current-plan-button">
                                    ✓ Current Plan
                                </button>
                            ) : plan.tier !== 'Free' ? (
                                <button
                                    onClick={() => handleSubscribe(plan.id)}
                                    disabled={
                                        checkoutLoading !== null ||
                                        (currentTier === 'Premium' && !isUpgrade)
                                    }
                                >
                                    {checkoutLoading === plan.id
                                        ? 'Redirecting...'
                                        : isUpgrade
                                            ? 'Upgrade'
                                            : currentTier === 'Premium'
                                                ? 'Included in Your Plan'
                                                : 'Subscribe'}
                                </button>
                            ) : null}
                        </div>
                    );
                })}
            </div>
        </div>
    );
}

export default SubscriptionPlans;
