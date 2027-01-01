// The catalog is ordered Monday through Sunday. Only merge consecutive days.
export function groupHours(days = []) {
  const groups = []
  for (const { day, opensAt, closesAt } of days) {
    const hours = opensAt ? opensAt + ' – ' + closesAt : 'Closed'
    const previous = groups.at(-1)
    if (previous?.hours === hours) {
      previous.end = day
    } else {
      groups.push({ start: day, end: day, hours, closed: !opensAt })
    }
  }
  return groups.map(({ start, end, hours, closed }) => ({
    day: start === end ? start : start + ' – ' + end,
    hours,
    closed,
  }))
}
