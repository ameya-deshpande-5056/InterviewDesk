import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserRole } from './auth.models';
import { AuthService } from './auth.service';

export const roleGuard: CanActivateFn = route => {
  const role = inject(AuthService).currentSession?.role;
  const allowedRoles = route.data['roles'] as UserRole[];

  return role !== undefined && allowedRoles.includes(role)
    ? true
    : inject(Router).createUrlTree(['/tickets']);
};
