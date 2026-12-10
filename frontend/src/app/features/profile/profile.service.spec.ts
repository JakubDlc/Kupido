import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideKupidoApi } from '../../core/api';
import { ProfileService } from './profile.service';

describe('ProfileService', () => {
  let service: ProfileService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideKupidoApi(), provideHttpClientTesting()] });
    service = TestBed.inject(ProfileService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('REQ-USR-01: loads and updates the own profile route', () => {
    service.getProfile().subscribe();
    expect(http.expectOne('/api/users/me').request.method).toBe('GET');

    service.updateProfile({ name: 'Anna', location: 'Wien', phone: '+43 1' }).subscribe();
    const request = http.expectOne('/api/users/me');
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ name: 'Anna', location: 'Wien', phone: '+43 1' });
  });

  it('REQ-USR-02: requests paged own listings', () => {
    service.getMyListings(2, 10).subscribe();
    const request = http.expectOne('/api/listings/mine?page=2&pageSize=10');
    expect(request.request.method).toBe('GET');
  });
});
