import type { AreaId, GradeId, SessionMode, SubjectId } from "./types";

export interface Option<T extends string> {
  id: T;
  label: string;
}

export const SUBJECTS: Option<SubjectId>[] = [
  { id: "math", label: "رياضيات" },
  { id: "physics", label: "فيزياء" },
  { id: "chemistry", label: "كيمياء" },
  { id: "biology", label: "أحياء" },
  { id: "english", label: "إنجليزي" },
  { id: "arabic", label: "عربي" },
  { id: "science", label: "علوم" },
  { id: "french", label: "فرنساوي" },
];

export const GRADES: Option<GradeId>[] = [
  { id: "primary5", label: "الخامس الابتدائي" },
  { id: "primary6", label: "السادس الابتدائي" },
  { id: "prep1", label: "الأول الإعدادي" },
  { id: "prep2", label: "الثاني الإعدادي" },
  { id: "prep3", label: "الثالث الإعدادي" },
  { id: "sec1", label: "الأول الثانوي" },
  { id: "sec2", label: "الثاني الثانوي" },
  { id: "sec3", label: "الثالث الثانوي" },
];

export const AREAS: Option<AreaId>[] = [
  { id: "sharq", label: "الشرق" },
  { id: "manakh", label: "المناخ" },
  { id: "zohour", label: "الزهور" },
  { id: "arab", label: "العرب" },
  { id: "janoub", label: "الجنوب" },
  { id: "dawahi", label: "الضواحي" },
  { id: "sharif", label: "حي الشريف" },
  { id: "portfouad", label: "بورفؤاد" },
];

export const MODES: Option<SessionMode>[] = [
  { id: "in_person", label: "حضوري" },
  { id: "online", label: "أونلاين" },
];

const index = <T extends string>(options: Option<T>[]) =>
  options.reduce<Record<string, string>>((acc, o) => {
    acc[o.id] = o.label;
    return acc;
  }, {});

export const subjectLabel = index(SUBJECTS);
export const gradeLabel = index(GRADES);
export const areaLabel = index(AREAS);
export const modeLabel = index(MODES);

export const subjectName = (id: SubjectId) => subjectLabel[id] ?? id;
export const gradeName = (id: GradeId) => gradeLabel[id] ?? id;
export const areaName = (id: AreaId) => areaLabel[id] ?? id;
export const modeName = (id: SessionMode) => modeLabel[id] ?? id;

export const isSubjectId = (v: string): v is SubjectId =>
  SUBJECTS.some((s) => s.id === v);
export const isGradeId = (v: string): v is GradeId => GRADES.some((g) => g.id === v);
export const isAreaId = (v: string): v is AreaId => AREAS.some((a) => a.id === v);
export const isMode = (v: string): v is SessionMode => MODES.some((m) => m.id === v);

export const stageName = (id: GradeId): string =>
  id.startsWith("primary") ? "ابتدائي" : id.startsWith("prep") ? "إعدادي" : "ثانوي";
