import { useMutation, useQueryClient, type MutationFunction, type QueryKey } from '@tanstack/react-query'
import { ApiError } from '../api/client'
import { useToast } from '../components/Toast'
export function useApiMutation<TData, TVariables>(mutationFn: MutationFunction<TData, TVariables>, invalidate: QueryKey[] = []) { const queryClient = useQueryClient(); const { show } = useToast(); return useMutation({ mutationFn, onSuccess: () => { invalidate.forEach(key => void queryClient.invalidateQueries({ queryKey: key })) }, onError: (error: unknown) => { const apiError = error instanceof ApiError ? error : undefined; show('error', apiError?.status === 403 ? 'You do not have permission to perform this action.' : apiError?.message ?? 'The request could not be completed.') } }) }
