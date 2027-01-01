/**
 * Domain types for the Modaresen Port Said marketplace frontend.
 *
 * These mirror the shape the .NET API will expose. When the API lands, only
 * `lib/teachers.ts` changes: the components and pages keep consuming these types.
 */

export type SubjectId =
  | "math"
  | "physics"
  | "chemistry"
  | "biology"
  | "english"
  | "arabic"
  | "science"
  | "french";

export type GradeId =
  | "primary5"
  | "primary6"
  | "prep1"
  | "prep2"
  | "prep3"
  | "sec1"
  | "sec2"
  | "sec3";

export type AreaId =
  | "sharq"
  | "manakh"
  | "zohour"
  | "arab"
  | "janoub"
  | "dawahi"
  | "sharif"
  | "portfouad";

/** How the lesson is delivered. Price is always quoted per mode. */
export type SessionMode = "in_person" | "online";

/** A single price. Price sits on teacher + subject + grade + area (+ mode), never on the teacher. */
export interface PricePoint {
  id: string;
  subject: SubjectId;
  grade: GradeId;
  area: AreaId;
  mode: SessionMode;
  /** Egyptian pounds per teaching hour. */
  pricePerHour: number;
}

export type VerificationKey = "identity" | "degree" | "phone" | "place";

/** Verification means the platform checked a document. It is never a quality rating. */
export interface VerificationItem {
  key: VerificationKey;
  label: string;
  detail: string;
  verified: boolean;
}

/** A review can only exist after an interaction both sides confirmed. */
export interface Review {
  id: string;
  author: string;
  /** Absent when the review comes from the API, which does not store the grade on a review. */
  grade?: GradeId;
  mode?: SessionMode;
  score: 1 | 2 | 3 | 4 | 5;
  text: string;
  /** ISO date of the confirmed session the review belongs to. */
  confirmedAt: string;
}

/** A lesson video: the YouTube id only, the player is built on the page. */
export interface VideoItem {
  videoId: string;
  title: string;
}

export interface Teacher {
  slug: string;
  name: string;
  headline: string;
  photo: string;
  cover: string;
  verified: boolean;
  /** Average of confirmed reviews only. */
  rating: number;
  reviewCount: number;
  confirmedSessions: number;
  yearsExperience: number;
  availableNow: boolean;
  homeArea: AreaId;
  areas: AreaId[];
  modes: SessionMode[];
  bio: string[];
  prices: PricePoint[];
  reviews: Review[];
  verification: VerificationItem[];
  /** YouTube lesson videos, at most six. */
  videos?: VideoItem[];
  /** True when the teacher chose to publish the number on the profile. */
  phoneIsPublic?: boolean;
  /** Only present when phoneIsPublic is true. */
  phoneNumber?: string | null;
  /** True while the teacher has a paid featured subscription. Off by default. */
  featured?: boolean;
}

/** The flattened shape a result card needs, so a card never receives the whole aggregate. */
export interface TeacherCard {
  slug: string;
  name: string;
  headline: string;
  photo: string;
  verified: boolean;
  rating: number;
  reviewCount: number;
  availableNow: boolean;
  modes: SessionMode[];
  subjects: SubjectId[];
  /** The matching price point, or the cheapest one when the visitor has not filtered. */
  pricePerHour: number;
  subject: SubjectId;
  grade: GradeId;
  area: AreaId;
  /** True while the teacher has a paid featured subscription. Off by default. */
  featured?: boolean;
}

export type SortKey = "rating" | "price_asc" | "price_desc";

export interface SearchFilters {
  subject?: SubjectId;
  grade?: GradeId;
  area?: AreaId;
  mode?: SessionMode;
  maxPrice?: number;
  q?: string;
  sort: SortKey;
  page: number;
  pageSize: number;
}

export interface SearchResult {
  items: TeacherCard[];
  total: number;
  page: number;
  pageSize: number;
  hasMore: boolean;
}

/** Contact requests: the teacher accepts, then the student confirms the session happened. */
export type ContactRequestStatus =
  | "pending_teacher"
  | "accepted"
  | "confirmed"
  | "declined"
  | "cancelled";

export interface ContactRequest {
  id: string;
  teacherSlug: string;
  studentName: string;
  subject: SubjectId;
  grade: GradeId;
  area: AreaId;
  status: ContactRequestStatus;
  createdAt: string;
  /** Teacher's phone is only exposed to the student once the teacher accepts. */
  teacherPhoneRevealedAt?: string;
}
