import Link from "next/link";
import { Star, VerifiedTick, Check } from "./Icons";
import Avatar from "./Avatar";
import { areaName, gradeName, modeName, stageName, subjectName } from "@/lib/taxonomy";
import type { TeacherCard as Card } from "@/lib/types";

export default function TeacherCard({
  card,
  variant = "tile",
}: {
  card: Card;
  variant?: "tile" | "row";
}) {
  const tags = [...card.modes.map(modeName), stageName(card.grade)];
  const href = `/teachers/${card.slug}`;

  const facts = (
    <div className="facts">
      <div className="fact">
        <span>المرحلة</span>
        <b>{gradeName(card.grade)}</b>
      </div>
      <div className="fact">
        <span>المنطقة</span>
        <b>{areaName(card.area)}</b>
      </div>
      {variant === "tile" && (
        <div className="fact">
          <span>المادة</span>
          <b>{subjectName(card.subject)}</b>
        </div>
      )}
    </div>
  );

  const body = (
    <div className="bd">
      <div className="name-row">
        <Link className="nm" href={href}>
          {card.name}
        </Link>
        {card.verified && <VerifiedTick />}
      </div>
      <div className="role">{card.headline}</div>
      <div className="rate">
        <Star />
        {card.rating.toFixed(1)} <span className="cnt">({card.reviewCount} تقييم)</span>
      </div>
      <div className="tags">
        {tags.map((t) => (
          <span className="tagp" key={t}>
            {t}
          </span>
        ))}
      </div>
      <div className="price-row">
        <div className="price">
          {card.pricePerHour} <small>ج/ساعة</small>
        </div>
      </div>
      {facts}
    </div>
  );

  if (variant === "row") {
    return (
      <article className="rcard">
        <div className="ph">
          <Avatar src={card.photo} name={card.name} />
        </div>
        {body}
        <Link className="btn-contact" href={href}>
          تواصل مع المدرس
        </Link>
      </article>
    );
  }

  return (
    <article className="tcard">
      <div className="ph">
        <Avatar src={card.photo} name={card.name} />
        {card.featured && <span className="tag tag-featured">مميز</span>}
        {card.verified && (
          <span className="tag">
            <Check size={9} color="currentColor" /> موثّق
          </span>
        )}
      </div>
      {body}
      <div className="cta">
        <Link className="btn btn-green" href={href}>
          تواصل مع المدرس
        </Link>
      </div>
    </article>
  );
}
