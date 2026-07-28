import React from 'react';
import { WaitlistModule } from '../features/waitlist/WaitlistModule.jsx';

export function WaitlistPage({ role }) {
  // role as string code: '10','2','3','4'
  return (
    <div className="waitlist-page-root"> 
      <WaitlistModule role={role} />
    </div>
  );
}

export default WaitlistPage;
