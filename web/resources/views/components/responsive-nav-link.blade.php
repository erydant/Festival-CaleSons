@props(['active'])

@php
$classes = ($active ?? false)
            ? 'block w-full ps-3 pe-4 py-2 border-l-4 border-accent-400 dark:border-accent-500 text-start text-base font-medium text-accent-50 dark:text-accent-100 bg-primary-700 dark:bg-primary-900/50 focus:outline-none focus:text-accent-100 dark:focus:text-accent-200 focus:bg-primary-700 dark:focus:bg-primary-900 focus:border-accent-300 dark:focus:border-accent-400 transition duration-150 ease-in-out'
            : 'block w-full ps-3 pe-4 py-2 border-l-4 border-transparent text-start text-base font-medium text-primary-100 dark:text-primary-200 hover:text-accent-200 dark:hover:text-accent-300 hover:bg-primary-700 dark:hover:bg-primary-800 hover:border-accent-500 dark:hover:border-accent-600 focus:outline-none focus:text-accent-200 dark:focus:text-accent-300 focus:bg-primary-700 dark:focus:bg-primary-800 focus:border-accent-500 dark:focus:border-accent-600 transition duration-150 ease-in-out';
@endphp

<a {{ $attributes->merge(['class' => $classes]) }}>
    {{ $slot }}
</a>
