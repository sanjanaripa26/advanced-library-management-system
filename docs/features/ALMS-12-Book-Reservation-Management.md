\# ALMS-12: Book Reservation Management



\## 1. Feature Information



Project: Advanced Library Management System (ALMS)



Feature: Book Reservation Management



Contributor: Nafsim Arefin Rizum



Module: Reservations and Fines



Status: Proposed / Documentation Only



Technology: ASP.NET Core MVC, C#, MySQL



\## 2. Feature Overview



The Book Reservation Management feature is designed to

allow registered library members to reserve books that

are currently unavailable.



The proposed system will maintain reservation queues,

track reservation status, and notify members when

reserved books become available.



\## 3. Objectives



\- Simplify the book reservation process.

\- Reduce manual reservation management.

\- Maintain an organized reservation queue.

\- Allow members to track reservation status.

\- Support librarians in managing reservations.

\- Improve library resource availability.



\## 4. User Roles



\### Member

\- Request a book reservation.

\- View reservation status.

\- Cancel an active reservation.



\### Librarian

\- View pending reservations.

\- Manage reservation queues.

\- Process available reserved books.



\### Administrator

\- Monitor reservation activities.

\- Configure reservation policies.

\- Review reservation records.



\## 5. Functional Requirements



FR-01: The system shall allow authenticated members

to request reservations for unavailable books.



FR-02: The system shall prevent duplicate active

reservations for the same member and book.



FR-03: The system shall maintain a reservation queue.



FR-04: Members shall be able to view their reservations.



FR-05: Members shall be able to cancel eligible reservations.



FR-06: Librarians shall be able to view and manage

pending reservations.



FR-07: The system shall update reservation status

when a reserved book becomes available.



FR-08: The system shall support notifications when

a reserved book is ready for collection.



\## 6. User Stories



US-01:

As a library member, I want to reserve an unavailable

book so that I can borrow it when it becomes available.



US-02:

As a library member, I want to track my reservations

so that I know their current status.



US-03:

As a librarian, I want to manage reservation queues

so that books can be allocated fairly.



US-04:

As an administrator, I want to monitor reservations

so that I can oversee library operations.



\## 7. Acceptance Criteria



AC-01:

Only authenticated members can submit reservations.



AC-02:

A member cannot create duplicate active reservations

for the same book.



AC-03:

Reservations are processed according to the

configured queue policy.



AC-04:

Members can view their reservation status.



AC-05:

Eligible reservations can be cancelled.



AC-06:

Librarians can view pending reservations.



AC-07:

Reservation status changes are recorded correctly.



AC-08:

Notifications are generated when reserved books

become available, if notification functionality

is enabled.



\## 8. Proposed Reservation Workflow



1\. Member logs into the ALMS application.

2\. Member searches the book catalogue.

3\. Member selects an unavailable book.

4\. Member requests a reservation.

5\. System validates reservation eligibility.

6\. System adds the reservation to the queue.

7\. Member can monitor reservation status.

8\. When a book becomes available, the system

&#x20;  processes the next eligible reservation.

9\. Member receives an availability notification.

10\. Librarian processes the book collection.



\## 9. Proposed Reservation Statuses



\- Pending

\- Ready for Collection

\- Completed

\- Cancelled

\- Expired



\## 10. Non-Functional Requirements



NFR-01:

Reservation operations shall require appropriate

role-based authorization.



NFR-02:

Reservation data shall be stored persistently.



NFR-03:

The system shall validate reservation requests.



NFR-04:

Reservation operations shall maintain data consistency.



NFR-05:

The reservation interface should be accessible

and easy to navigate.



\## 11. Future Implementation Scope



Potential implementation components include:



\- Reservation model

\- Reservation controller

\- Reservation database table

\- Reservation queue management

\- Member reservation interface

\- Librarian reservation interface

\- Reservation notification service

\- Automated reservation tests



\## 12. Implementation Status



This document defines the proposed requirements and

design scope for Book Reservation Management.



It does not represent a completed or tested

implementation.



The feature requires development, integration,

and testing before being considered operational.



\## 13. Contributor Information



Name: Nafsim Arefin Rizum



Contribution Type: Software Requirements Documentation



Project: Advanced Library Management System



Git Branch: docs/ALMS-book-reservation-rizum

