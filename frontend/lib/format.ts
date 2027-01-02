/**
 * Dates and numbers on the site use Latin digits everywhere.
 * Mixing Arabic-Indic digits with Latin ones in the same line is what makes a range or a date
 * look flipped on a phone, so one helper keeps them consistent.
 */
export const DATE_LOCALE = "ar-EG-u-nu-latn";

export function formatDate(value: string | number | Date | null | undefined): string {
  if (!value) return "—";
  const date = value instanceof Date ? value : new Date(value);
  if (Number.isNaN(date.getTime())) return "—";
  return date.toLocaleDateString(DATE_LOCALE);
}

export function formatDateTime(value: string | number | Date | null | undefined): string {
  if (!value) return "—";
  const date = value instanceof Date ? value : new Date(value);
  if (Number.isNaN(date.getTime())) return "—";
  return date.toLocaleString(DATE_LOCALE);
}
