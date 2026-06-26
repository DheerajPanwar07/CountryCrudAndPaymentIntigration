import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';

interface Country {
  id: number;
  name: string;
  code: string;
  capital: string;
  population: number;
  paymentStatus?: 'Pending' | 'Paid' | 'Failed';
}

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  title = 'Country Management';
  countries: Country[] = [];
  showModal = false;
  isEditMode = false;
  deleteConfirmId: number | null = null;
  form: Country = this.emptyForm();

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.loadCountries();
  }

  loadCountries() {
    this.http.get<Country[]>('/api/country').subscribe({
      next: (data) => (this.countries = data),
      error: (err) => console.error(err)
    });
  }

  payCountry(country: Country) {
    this.http.post<{ orderId: string }>('/api/payment/create-order', {
      countryId: country.id,
      amount: 499
    }).subscribe({
      next: (res) => {
        const options = {
          key: 'rzp_test_T5pjpgQNPRC1Ce',
          amount: 49900,
          currency: 'INR',
          name: 'Country Crud Premium',
          description: `Unlock Premium access for ${country.name}`,
          order_id: res.orderId,
          handler: (payRes: any) => {
            this.http.post<{ success: boolean }>('/api/payment/verify', {
              orderId: payRes.razorpay_order_id,
              paymentId: payRes.razorpay_payment_id,
              signature: payRes.razorpay_signature
            }).subscribe({
              next: (verifyRes) => {
                if (verifyRes.success) {
                  country.paymentStatus = 'Paid';
                  alert(`Payment Successful for ${country.name}!`);
                } else {
                  country.paymentStatus = 'Failed';
                  alert(`Payment Verification Failed for ${country.name}!`);
                }
              },
              error: (err) => {
                country.paymentStatus = 'Failed';
                console.error(err);
                alert(`Error verifying payment for ${country.name}!`);
              }
            });
          },
          prefill: {
            name: 'Dheer',
            email: 'dheer@example.com',
            contact: '9999999999'
          },
          theme: {
            color: '#10b981'
          }
        };
        const rzp = new (window as any).Razorpay(options);
        rzp.open();
      },
      error: (err) => {
        console.error(err);
        alert('Could not initiate payment. Please try again.');
      }
    });
  }

  openAddModal() {
    this.form = this.emptyForm();
    this.isEditMode = false;
    this.showModal = true;
  }

  openEditModal(country: Country) {
    this.form = { ...country };
    this.isEditMode = true;
    this.showModal = true;
  }

  closeModal() {
    this.showModal = false;
  }

  saveCountry() {
    if (this.isEditMode) {
      this.http.put<Country>(`/api/country/${this.form.id}`, this.form).subscribe({
        next: (updated) => {
          const idx = this.countries.findIndex(c => c.id === updated.id);
          if (idx !== -1) this.countries[idx] = updated;
          this.closeModal();
        },
        error: (err) => console.error(err)
      });
    } else {
      this.http.post<Country>('/api/country', this.form).subscribe({
        next: (created) => {
          this.countries.push(created);
          this.closeModal();
        },
        error: (err) => console.error(err)
      });
    }
  }

  confirmDelete(id: number) {
    this.deleteConfirmId = id;
  }

  cancelDelete() {
    this.deleteConfirmId = null;
  }

  deleteCountry(id: number) {
    this.http.delete(`/api/country/${id}`).subscribe({
      next: () => {
        this.countries = this.countries.filter(c => c.id !== id);
        this.deleteConfirmId = null;
      },
      error: (err) => console.error(err)
    });
  }

  formatPopulation(pop: number): string {
    return pop.toLocaleString();
  }

  private emptyForm(): Country {
    return { id: 0, name: '', code: '', capital: '', population: 0 };
  }
}
