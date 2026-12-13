@props(['active'])

@php
$classes = ($active ?? false)
            ? 'inline-flex items-center px-1 pt-1 border-b-2 border-accent-400 dark:border-accent-500 text-sm font-medium leading-5 text-accent-50 dark:text-accent-50 focus:outline-none focus:border-accent-300 transition duration-150 ease-in-out'
            : 'inline-flex items-center px-1 pt-1 border-b-2 border-transparent text-sm font-medium leading-5 text-primary-100 dark:text-primary-200 hover:text-accent-200 dark:hover:text-accent-300 hover:border-accent-500 dark:hover:border-accent-600 focus:outline-none focus:text-accent-200 dark:focus:text-accent-300 focus:border-accent-500 dark:focus:border-accent-600 transition duration-150 ease-in-out';
@endphp

<a {{ $attributes->merge(['class' => $classes]) }}>
    {{ $slot }}
</a>
