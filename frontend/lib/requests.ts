import type { ContactRequest, ContactRequestStatus, Teacher } from "./types";

/**
 * Contact-request and review rules, mirrored from the domain layer of the .NET API.
 *
 * Flow: visitor sends a request -> teacher accepts (phone is revealed now) ->
 * the lesson happens -> the student confirms it -> only then can a review be written.
 * A review cannot exist without a request in `confirmed`.
 */

export const STATUS_LABELS: Record<ContactRequestStatus, string> = {
  pending_teacher: "مستني رد المدرس",
  accepted: "المدرس قبل، اكمل واكد الحصة",
  confirmed: "حصة مؤكدة من الطرفين",
  declined: "المدرس اعتذر",
  cancelled: "الطلب ملغي",
};

/** The teacher's number is only visible after the teacher accepts. */
export function canSeeTeacherPhone(request: ContactRequest): boolean {
  return request.status === "accepted" || request.status === "confirmed";
}

/** Only the student side can confirm a session the teacher accepted. */
export function canStudentConfirm(request: ContactRequest): boolean {
  return request.status === "accepted";
}

/** Reviews are allowed only after both sides confirmed the same interaction. */
export function canWriteReview(request: ContactRequest | null): boolean {
  return request?.status === "confirmed";
}

/** A visitor cannot open a second open request with the same teacher. */
export function canRequestContact(
  teacher: Teacher,
  existing: ContactRequest | null,
): boolean {
  if (!teacher.verified) return false;
  return !existing || existing.status === "declined" || existing.status === "cancelled";
}

/** What the profile shows for a teacher who has no reviews yet. */
export function reviewsEmptyState(reviewCount: number): string | null {
  return reviewCount === 0
    ? "لسه مفيش تقييمات للمدرس ده. التقييم بيتكتب بعد أول حصة يأكدها الطرفين."
    : null;
}
