import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddGroupExpense } from './add-group-expense';

describe('AddGroupExpense', () => {
  let component: AddGroupExpense;
  let fixture: ComponentFixture<AddGroupExpense>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddGroupExpense]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddGroupExpense);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
