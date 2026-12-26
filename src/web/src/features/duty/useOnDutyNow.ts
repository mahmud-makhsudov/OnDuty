import { useQuery } from '@tanstack/react-query';
import { getOnDutyNow } from './getOnDutyNow';

export function useOnDutyNow(slug: string) {
  return useQuery({
    queryKey: ['on-duty', slug],
    queryFn: () => getOnDutyNow(slug),
  });
}
